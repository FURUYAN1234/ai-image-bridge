// Build using the Windows .NET Framework compiler. No elevated rights or service.
using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;
using System.Threading;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

internal static class StartupUpdate {
    internal static readonly string Root = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\');
    internal static readonly JavaScriptSerializer Json = new JavaScriptSerializer();
    const int MaxZip = 128 * 1024 * 1024;
    internal static string Join(string dir,string file) { return Path.Combine(dir,file); }
    internal static void Require(bool ok) { if(!ok) throw new InvalidDataException(); }
    internal static Version Parse(string s) {
        Require(s!=null && Regex.IsMatch(s,@"\A(0|[1-9]\d{0,5})(\.(0|[1-9]\d{0,5})){2}\z"));
        return Version.Parse(s);
    }
    internal static void Safe(string path) {
        for(string p=Path.GetFullPath(path); p!=null; p=Path.GetDirectoryName(p))
            Require((File.GetAttributes(p)&FileAttributes.ReparsePoint)==0);
    }
    internal static string Hash(string file) {
        using(var stream=File.OpenRead(file))
        using(var sha=SHA256.Create())
            return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","").ToLowerInvariant();
    }
    internal static void Status(string state) {
        try {
            var dir=Directory.CreateDirectory(Join(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),Product));
            Safe(dir.FullName);
            string dest=Join(dir.FullName,"startup-update.txt");
            if(File.Exists(dest)) Safe(dest);
            File.WriteAllText(dest,DateTimeOffset.Now.ToString("o")+" "+state+Environment.NewLine);
        } catch {}
    }
    public class Release { public string tag_name; public bool? draft,prerelease; public Asset[] assets; }
    public class Asset { public string name,state,browser_download_url,digest; public long size; }
    internal static Asset Choose(Release[] releases,Version current,out Version next) {
        next=current;
        Asset result=null;
        foreach(var r in releases) {
            if(r.draft!=false || !(r.prerelease==false || (Beta && r.prerelease==true)) ||
                r.tag_name==null || !r.tag_name.StartsWith("v")) continue;
            Version v;
            try {v=Parse(r.tag_name.Substring(1));} catch(InvalidDataException){continue;}
            if(v<=next) continue;
            string name=Filename(v);
            var found=r.assets.Where(a=>a.name==name).ToArray();
            if(found.Length==0) continue;
            Require(found.Length==1);
            Asset a1=found[0];
            Require(a1.state=="uploaded" && a1.size>0 && a1.size<=MaxZip &&
                Regex.IsMatch(a1.digest??"",@"\Asha256:[0-9a-f]{64}\z") &&
                a1.browser_download_url=="https://github.com/FURUYAN1234/"+Repo+"/releases/download/v"+v+"/"+name);
            next=v; result=a1;
        }
        return result;
    }
    static void Receive(string url,Stream output,long max,bool asset) {
        var timer=Stopwatch.StartNew();
        for(int n=0;n<4;n++) {
            var req=(HttpWebRequest)WebRequest.Create(url);
            req.UserAgent="FURU-Startup-Update/1";
            req.AllowAutoRedirect=false;
            req.Timeout=req.ReadWriteTimeout=asset?20000:8000;
            using(var res=(HttpWebResponse)req.GetResponse()) {
                if(asset && (int)res.StatusCode>=300 && (int)res.StatusCode<400) {
                    var u=new Uri(res.Headers["Location"],UriKind.Absolute);
                    Require(u.Scheme=="https" && u.IsDefaultPort && u.UserInfo=="" &&
                        (u.Host=="release-assets.githubusercontent.com" || u.Host=="objects.githubusercontent.com"));
                    url=u.AbsoluteUri; continue;
                }
                Require(res.StatusCode==HttpStatusCode.OK && res.ContentLength<=max);
                using(var input=res.GetResponseStream()) {
                    byte[] buf=new byte[65536];
                    int count;
                    while((count=input.Read(buf,0,buf.Length))>0) {
                        Require(output.Length+count<=max && timer.Elapsed.TotalSeconds<(asset?240:20));
                        output.Write(buf,0,count);
                    }
                }
                return;
            }
        }
        throw new InvalidDataException();
    }
    internal static Release[] Query() {
        ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
        using(var data=new MemoryStream()) {
            Receive("https://api.github.com/repos/FURUYAN1234/"+Repo+"/releases?per_page=10",data,2000000,false);
            return Json.Deserialize<Release[]>(Encoding.UTF8.GetString(data.ToArray()));
        }
    }
    internal static HashSet<string> Extract(string zip,string folder,string prefix) {
        var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        long total=0;
        using(var archive=ZipFile.OpenRead(zip)) {
            Require(archive.Entries.Count<=5000);
            foreach(var entry in archive.Entries) {
                Require(entry.FullName.StartsWith(prefix,StringComparison.Ordinal));
                string name=entry.FullName.Substring(prefix.Length);
                Require(name.Length<230 && names.Add(name) && ((entry.ExternalAttributes>>16)&0xf000)!=0xa000);
                foreach(string part in name.Split('/')) {
                    Require(part.Length>0 && part.TrimEnd(' ','.')==part && part.IndexOfAny(Path.GetInvalidFileNameChars())<0 &&
                        !Regex.IsMatch(part,@"^(CON|NUL|PRN|AUX|COM\d|LPT\d)(\.|$)",RegexOptions.IgnoreCase));
                }
                Require(entry.Length>=0 && entry.Length<=MaxZip && (total+=entry.Length)<=512L*1024*1024);
                var path=Join(folder,name);
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                Safe(Path.GetDirectoryName(path));
                using(var input=entry.Open())
                using(var output=new FileStream(path,FileMode.CreateNew,FileAccess.Write)) {
                    byte[] buf=new byte[65536];
                    int n;
                    while((n=input.Read(buf,0,buf.Length))>0) {
                        Require(output.Length+n<=entry.Length);
                        output.Write(buf,0,n);
                    }
                    Require(output.Length==entry.Length);
                }
            }
        }
        return names;
    }
    internal static void Update(Version current) {
        if(File.Exists(Join(Root,"disable-auto-update.txt"))) {Status("disabled");return;}
        using(var mutex=new Mutex(false,@"Local\FURU.Startup."+Product)) {
            try {if(!mutex.WaitOne(0))return;} catch(AbandonedMutexException){}
            try {
                Status("checking "+current);
                Version next;
                var releases=Query();
                Asset asset=Choose(releases,current,out next);
                Require(releases.Length>0);
                if(asset==null){Status("current "+current);return;}
                string stage=Join(StagingParent,"FuruUpdate-"+Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(stage);
                try {
                    Safe(stage);
                    string zip=Join(stage,"download.zip");
                    using(var output=new FileStream(zip,FileMode.CreateNew,FileAccess.Write))
                        Receive(asset.browser_download_url,output,asset.size,true);
                    Require(new FileInfo(zip).Length==asset.size && "sha256:"+Hash(zip)==asset.digest);
                    string files=Join(stage,"files");
                    var names=Extract(zip,files,Prefix);
                    Verify(files,names,next);
                    Status("verified "+next);
                    Apply(files,current,next);
                    Status("installed "+next);
                } finally {
                    // This randomly created directory contains only our archive and regular files.
                    if(Directory.Exists(stage)){Safe(stage); Directory.Delete(stage,true);}
                }
            } finally {mutex.ReleaseMutex();}
        }
    }

    const string Product="AIImageBridge", Repo="ai-image-bridge", Prefix="";
    static readonly bool Beta=false;
    static string StagingParent {get{return Path.GetTempPath();}}
    static string Filename(Version v){return "AI-Image-Bridge-"+v+"-Windows-x64.zip";}
    static readonly string[] Managed={"AIImageBridge.cpm","BridgeUpdate.exe","LICENSE","THIRD_PARTY_NOTICES.md",
        "licenses/SDPlugin-Unlicense.txt","licenses/nlohmann-json-MIT.txt",
        "manuals/AI-Image-Bridge-Manual.pdf","manuals/OpenAI-API-Setup.pdf","manuals/Gemini-API-Setup.pdf","manifest.json"};
    public class Manifest {
        public string name,variant,version,pluginSha256;
        public Dictionary<string,string> files;
    }
    static Manifest Read(string dir) {
        Safe(Join(dir,"manifest.json"));
        var m=Json.Deserialize<Manifest>(File.ReadAllText(Join(dir,"manifest.json")));
        Require(m.name=="AI Image Bridge" && m.variant=="unofficial" && m.files["AIImageBridge.cpm"]==m.pluginSha256);
        return m;
    }
    internal static void Verify(string dir,HashSet<string> names,Version v) {
        var m=Read(dir);
        Require(Parse(m.version)==v);
        foreach(string name in Managed) {
            Safe(Join(dir,name));
            if(name!="manifest.json") Require(Hash(Join(dir,name))==m.files[name]);
        }
        var info=FileVersionInfo.GetVersionInfo(Join(dir,"AIImageBridge.cpm"));
        Require(info.ProductName=="AI Image Bridge" && info.SpecialBuild=="SDPlugin Compatibility SDK" &&
            info.ProductVersion==m.version);
        if(names!=null) {
            Require(names.SetEquals(m.files.Keys.Concat(new[]{"manifest.json","SHA256SUMS.json"})));
            foreach(var pair in m.files) Require(names.Contains(pair.Key) && Hash(Join(dir,pair.Key))==pair.Value);
        }
    }
    static bool HostRunning() {
        return Process.GetProcessesByName("CLIPStudioPaint").Length!=0;
    }
    internal static void Apply(string files,Version current,Version next) {
        Require(next>current);
        // Never close a document, inject code or restart the host.
        string verifiedManifest=Hash(Join(files,"manifest.json"));
        while(HostRunning()) {
            if(File.Exists(Join(Root,"disable-auto-update.txt")) || !File.Exists(Join(Root,"manifest.json"))) throw new OperationCanceledException();
            Thread.Sleep(3000);
        }
        Verify(Root,null,current);
        Require(verifiedManifest==Hash(Join(files,"manifest.json")));
        Verify(files,null,next);
        Require(!File.Exists(Join(Root,"disable-auto-update.txt")));
        var parent=Join(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AIImageBridge");
        var backup=Join(Join(parent,"backups"),DateTime.UtcNow.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N"));
        var written=new List<string>();
        foreach(string name in Managed) {
            string old=Join(backup,name);
            Directory.CreateDirectory(Path.GetDirectoryName(old));
            Safe(Path.GetDirectoryName(old));
            File.Copy(Join(Root,name),old);
            Require(Hash(old)==Hash(Join(Root,name)));
        }
        string previous=Join(Root,"BridgeUpdate-"+Guid.NewGuid().ToString("N")+".old");
        try {
            Require(!HostRunning());
            foreach(string name in Managed) {
                string to=Join(Root,name);
                string temp=to+"."+Guid.NewGuid().ToString("N")+".tmp";
                try {
                    File.Copy(Join(files,name),temp);
                    if(name=="BridgeUpdate.exe") {
                        File.Move(to,previous);
                        written.Add(name);
                        File.Move(temp,to);
                    } else {
                        File.Replace(temp,to,null);
                        written.Add(name);
                    }
                } finally {if(File.Exists(temp)) File.Delete(temp);}
            }
            Verify(Root,null,next);
            try {File.Delete(previous);} catch(IOException){} catch(UnauthorizedAccessException){}
        } catch {
            written.Reverse();
            foreach(string name in written) {
                if(name=="BridgeUpdate.exe") {
                    if(File.Exists(Join(Root,name))) File.Delete(Join(Root,name));
                    File.Move(previous,Join(Root,name));
                } else File.Copy(Join(backup,name),Join(Root,name),true);
            }
            throw;
        }
    }
    static int Main() {
        try {
            var current=Parse(Read(Root).version);
            Verify(Root,null,current);
            Update(current);
            return 0;
        } catch(Exception e) {Status("skipped "+e.GetType().Name); return 1;}
    }
}
