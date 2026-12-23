using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
public class Setup:Form {
 const string Game="PUKEY_GODDESS_SHOT_TRICK";
 static string[] legacy={"zzzAR_P.pak","zzzAR_P.ucas","zzzAR_P.utoc"};
 static string[] parts={"zzzFA_P.pak","zzzFA_P.ucas","zzzFA_P.utoc"};
 static string[] ar={"112684312534C76466BC08637B196A3CA113656713C4F3C999F77F6C725822D5","868F732A375BEDEB59E1E03999107ACB9E0699E239351915E2B6B9F570E3B6D5","894DB71C39CB5B4A8A47F81DFE0B3D3FD878625573C9D00B905AFA29FE0AED00"};
 static Stream Resource(string name){return Assembly.GetExecutingAssembly().GetManifestResourceStream(name);}
 static string Hash(Stream s){using(s)using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(s)).Replace("-","");}
 static string[] fa=parts.Select(x=>Hash(Resource(x))).ToArray();
 static string FindGame(string input){
 string path=input.Trim().Trim('"');
 if(path.Length==0)throw new Exception("پوشهٔ بازی را انتخاب کنید.");
 if(File.Exists(path)){
 if(!path.EndsWith(".exe",StringComparison.OrdinalIgnoreCase))throw new Exception("ابتدا بازی را از حالت فشرده خارج کنید، سپس فایل اجرایی بازی را انتخاب کنید.");
 path=Path.GetDirectoryName(Path.GetFullPath(path));}
 var dir=new DirectoryInfo(path);
 for(int i=0;i<5 && dir!=null;i++,dir=dir.Parent){
 foreach(string rel in new[]{Game+@"\Content\Paks",@"Content\Paks","Paks","",@"PUKEY GODDESS SHOT TRICK\"+Game+@"\Content\Paks"}){
 var p=Path.Combine(dir.FullName,rel);var b=Path.Combine(p,Game+"-Windows");
 if(!File.Exists(b+".utoc"))continue;
 if(Hash(File.OpenRead(b+".utoc"))!="ECC47F9FE5D81E2D5B95E552F92FB07D4D1CA243726C0D4091EC2B641F91CB25"||!File.Exists(b+".pak")||!File.Exists(b+".ucas")||new FileInfo(b+".pak").Length!=592616620||new FileInfo(b+".ucas").Length!=390353968)throw new Exception("نسخهٔ بازی متفاوت است یا فایل‌های آن ناقص‌اند. تغییری انجام نشد.");
 return p;}
 if(i==0 && dir.Name!=Game && dir.Name!="Win64" && dir.Name!="Binaries" && dir.Name!="Content")break;
 }
 throw new Exception("بازی پیدا نشد. پوشهٔ اصلی بازی یا فایل اجرایی آن را انتخاب کنید.");
 }
 static readonly string[][] prior={new string[]{"9C367ACA4FF0F4463671AF043AEFB8E2023639AFC7D5989393F03DFCAB933CA0","22E6366D86095C4E3B1FE1F185144AB00E337A6FA707F2E7C7C637AC0D1AF17D","7CCEE7B263B852B5E5A958CEE945D6758C0DEA00FBBD96F8764F22F642A9664B"},new string[]{"EE0F58323F5F324D0D74135BADEA6339E8A46ACD943D505E1EF18715D0285570","2B45CCE07BE2F21D22BF2EA873708A759B9903A620FF2F710849490EA6EB8246","44CB4A0B132F8B6A2709E8CA698BA6836B650246842C675745040934866FAA39"},new string[]{"EE0F58323F5F324D0D74135BADEA6339E8A46ACD943D505E1EF18715D0285570","F467CC9260C6B77CC5390D71BBFED93264759902D2C0DF79DC0F01A68C1BEA14","B2C8123973F5B354790E20E4EBD4F10DF1E5367155CE4D2907A802ADC35EA43A"}};
 static int State(string p,string suffix,bool previous=false){
 var files=(previous?legacy:parts).Select(x=>Path.Combine(p,x+suffix)).ToArray();
 if(!files.Any(File.Exists))return 0;
 if(files.All(File.Exists)){
 var hashes=files.Select(x=>Hash(File.OpenRead(x))).ToArray();
 if(hashes.SequenceEqual(ar))return 1;
 if(hashes.SequenceEqual(fa))return 2; if(prior.Any(v=>hashes.SequenceEqual(v)))return 3;}
 throw new Exception("فایل هم‌نام ناشناس یا مجموعهٔ ناقص پیدا شد. برای جلوگیری از تداخل، نصب متوقف شد.");
 }
 public static string Run(string path,bool remove){
 string p=FindGame(path),bak=".before-farsi";
 int active=State(p,""),prev=State(p,"",true),saved=State(p,bak,true);
 if((active!=0&&active!=2)||(prev!=0&&active!=0))throw new Exception("چند بستهٔ ناسازگار پیدا شد.");
 int current=active==2?2:prev;
 if(remove && current<2)throw new Exception("فارسی‌ساز نصب نیست.");
 if(!remove && current==2)return "فارسی‌ساز از قبل نصب است.";
 if(saved!=0 && (current<2||saved!=1))throw new Exception("نسخهٔ پشتیبان قبلی پیدا شد. برای حفظ آن عملیات متوقف شد.");
 string tmp=Path.Combine(p,"fa-"+Guid.NewGuid().ToString("N"));
 Directory.CreateDirectory(tmp);
 var undo=new Stack<Action>();
 Action<string,string> move=(x,y)=>{File.Move(x,y);undo.Push(()=>File.Move(y,x));};
 try{
 if(!remove){
 foreach(string x in parts)using(var s=Resource(x))using(var f=new FileStream(Path.Combine(tmp,x),FileMode.CreateNew))s.CopyTo(f);
 if(State(tmp,"")!=2)throw new Exception("خطا در بررسی بسته.");
 }
 foreach(string x in parts){
 string dst=Path.Combine(p,x),priorPath=Path.Combine(p,legacy[Array.IndexOf(parts,x)]),old=priorPath+bak,stage=Path.Combine(tmp,x);
 if(remove){move(active==2?dst:priorPath,stage);if(saved==1)move(old,priorPath);}
 else{if(current==1)move(priorPath,old);if(current==3)move(priorPath,stage+".old");move(stage,dst);}
 }
 if(State(p,"")!=(remove?0:2)||State(p,"",true)!=(remove?saved:0))throw new Exception("خطا در بررسی نصب.");
 }catch{while(undo.Count>0)undo.Pop()();throw;}
 finally{try{foreach(string x in parts){string file=Path.Combine(tmp,x);int i=Array.IndexOf(parts,x);foreach(string v in new[]{file,file+".old"})if(File.Exists(v)){string h=Hash(File.OpenRead(v));if(h==fa[i]||prior.Any(a=>a[i]==h))File.Delete(v);}}Directory.Delete(tmp);}catch(IOException){}}
 return remove?(saved==1?"فارسی‌ساز حذف و بستهٔ قبلی بازیابی شد.":"فارسی‌ساز حذف شد."):"نصب انجام شد. اگر زبان خودکار عوض نشد، در تنظیمات زبان، فارسی را انتخاب کنید.";
 }
 TextBox box=new TextBox();
 Color ink=Color.FromArgb(244,238,233),rose=Color.FromArgb(157,45,82);
 Label Caption(string s,int y,int size,int height){
 var l=new Label{Text=s,Bounds=new Rectangle(26,y,588,height),TextAlign=ContentAlignment.MiddleRight,Font=new Font("Tahoma",size),RightToLeft=RightToLeft.Yes};Controls.Add(l);return l;}
 Button Btn(string s,int x,int y,int w,bool hi,Action a){
 var b=new Button{Text=s,Bounds=new Rectangle(x,y,w,44),FlatStyle=FlatStyle.Flat,BackColor=hi?rose:Color.FromArgb(58,49,66),ForeColor=ink,Cursor=Cursors.Hand};
 b.FlatAppearance.BorderSize=0;b.Click+=(o,e)=>{try{UseWaitCursor=true;a();}catch(Exception err){Info(err.Message);}finally{UseWaitCursor=false;}};Controls.Add(b);return b;}
 void Info(string s){MessageBox.Show(this,s,Text,MessageBoxButtons.OK,MessageBoxIcon.Information,MessageBoxDefaultButton.Button1,MessageBoxOptions.RtlReading|MessageBoxOptions.RightAlign);}
 public Setup(){
 Text="فارسی‌ساز  |  Drunken Goddess Reflux";Font=new Font("Tahoma",10);BackColor=Color.FromArgb(31,25,38);ForeColor=ink;ClientSize=new Size(640,387);FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
 Caption("فارسی‌ساز الههٔ مست",14,20,49);
 Caption("بازی را ببندید و پوشه یا فایل اجرایی بازی را اینجا بکشید یا انتخاب کنید.",69,10,34);
 box.SetBounds(26,115,588,32);box.Font=new Font("Segoe UI",11);Controls.Add(box);
 Btn("انتخاب پوشه",462,162,152,false,()=>{using(var f=new FolderBrowserDialog{ShowNewFolderButton=false,Description="پوشهٔ بازی را انتخاب کنید"})if(f.ShowDialog()==DialogResult.OK)box.Text=f.SelectedPath;});
 Btn("انتخاب فایل بازی",300,162,150,false,()=>{using(var f=new OpenFileDialog{Filter="Game |*.exe"})if(f.ShowDialog()==DialogResult.OK)box.Text=f.FileName;});
 Btn("راهنما و مجوزها",26,162,155,false,HelpTextWindow);
 Caption("زبان‌های بازی فارسی و انگلیسی خواهند بود. نسخهٔ قبلی فارسی‌ساز خودکار به‌روز می‌شود.",220,9,49);
 AcceptButton=Btn("نصب یا به‌روزرسانی",300,285,314,true,()=>Info(Run(box.Text,false)));
 Btn("حذف فارسی‌ساز",26,285,260,false,()=>Info(Run(box.Text,true)));
 Caption("نسخهٔ ۱٫۳     •     ترجمه شده توسط کانال GameSekai_farsi",340,9,32).ForeColor=Color.Thistle;
 AllowDrop=true;DragEnter+=(o,e)=>{if(e.Data.GetDataPresent(DataFormats.FileDrop))e.Effect=DragDropEffects.Copy;};DragDrop+=(o,e)=>box.Text=((string[])e.Data.GetData(DataFormats.FileDrop))[0];
 }
 void HelpTextWindow(){
 using(var f=new Form{Text="راهنما و مجوزها",Size=new Size(650,500),StartPosition=FormStartPosition.CenterParent}){
 var tabs=new TabControl{Dock=DockStyle.Fill};f.Controls.Add(tabs);
 foreach(string n in new[]{"Guide","Vazirmatn","Lalezar"})using(var reader=new StreamReader(Resource(n))){
 var page=new TabPage(n=="Guide"?"راهنما":n);page.Controls.Add(new RichTextBox{Dock=DockStyle.Fill,ReadOnly=true,Font=Font,RightToLeft=n=="Guide"?RightToLeft.Yes:RightToLeft.No,Text=reader.ReadToEnd()});tabs.TabPages.Add(page);}
 f.ShowDialog(this);}
 }
 [STAThread]public static void Main(){Application.EnableVisualStyles();Application.Run(new Setup());}
}

