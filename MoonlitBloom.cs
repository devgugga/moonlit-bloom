// MOONLIT BLOOM   |   LOVE ME   |   1080 x 1920   |   30 fps
// Build in Windows Command Prompt. Embedding this file lets the film draw its own code.
// "%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /optimize+ /platform:x64 /resource:MoonlitBloom.cs,MoonlitBloom.cs MoonlitBloom.cs
// MoonlitBloom.exe --clip "audio.mp3"   use 20 seconds of local audio starting at 102.05 s
// MoonlitBloom.exe --silent             render without audio
// MoonlitBloom.exe 7 17.7 19            save a PNG at each timestamp in seconds
// MP4 export requires FFmpeg with libx264 in this folder or on PATH.
// Export overwrites MoonlitBloom.mp4. The soundtrack is separate from the source.

using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System;

sealed class MoonlitBloom {
    void GrowTrunk() {
        ClearCanvas();
        foreach (Branch b in branches)
            Bark(b);
        RevealTrunk();
    }

    void Bloom() {
        petalLayer = true;
        for (int i = 0; i < flowers.Count; i++)
            OpenBud(flowers[i], i + 1);
        petalLayer = false;
    }

    void Birds() {
        if (t < 6 || t > 15) return;
        ClearCanvas();
        for (int i = 6; i >= 0; i--)
            FlyAcrossMoon(i);
        DrawFlock();
    }

    void FallingLeaf() {
        if (t < 11.85) return;
        double x = Curve(1), y = Curve(2);
        double angle = Curve(3);
        DriftToWater(x, y, angle);
    }

    void Ripples() {
        double x = WaterX(HitX);
        double y = WaterY(HitD);
        SpreadWaves(x, y);
        Droplets(x, y);
    }

    void ClearCanvas() {
        Array.Clear(shape, 0, shape.Length);
    }
    void RevealTrunk() {
        for (int y = 0; y < Scene; y += 8) {
            double height = Sat((shore - y)/815);
            double arrival = height*2.79 - .12;
            if (t >= arrival - .5)
                DrawBark(y, height, arrival);
        }
    }
    void Twig(Vec p, double a, double length, double radius, int level) {
        Vec q = p + new Vec(C(a)*length, S(a)*length, R(-.55, .55)*length);
        if (q.x < 110 || q.x > 967) q.x = L(p.x, q.x, .55);
        if (q.y < (q.x > 572 ? 411 : 555)) q.y = L(p.y, q.y, .55);
        Split(p, q, radius, radius*.62, 3, 3);
        if (level <= 1) {
            Cluster(q, R(28, 54), level == 0 ? 19 : 12);
            if (level == 0) return;
        }
        Fork(q, a, length, radius, level, p);
    }
    void Night() {
        double fade = Ease(.36, 4.84, t);
        double radius = 112 + 8*Ease(5, 12, t);
        double cx = 338 - 35*Ease(3, 14, t);
        double cy = 206 - 44*Ease(1.4, 8, t);
        Stars(fade);
        Moon(cx, cy, radius, fade);
        Mountains(fade);
    }
    void OpenBud(Flower flower, int id) {
        double seed = Hash(121 + id);
        double age = t - flower.birth;
        if (age < -1.46 || seed < .21) return;
        Vec p = Wind(flower.p);
        OpenFlower(flower, id, age, seed, p);
    }

    void Air(bool near) {
        for (int i = 0; i < fall.Count; i++) {
            Flake f = fall[i];
            double age = t - f.start;
            if (age < 0 || age > f.life) continue;
            bool close = f.seed > .945;
            if (close != near) continue;
            Drift(f, age, i, close);
        }
        if (near) {
            Impact(370, shore + 94, 12.07);
            Impact(688, shore + 58, 12.41);
        }
    }
    void FlyAcrossMoon(int i) {
        double u = (t - 6.48 - .303*i)/6.13;
        double x = 1220 - 1620*u + 80*S(Pi*u);
        if (x < -390 || x > 1300) return;
        double y = 342 - 156*Ease(-.1, .57, u) - 92*u + 49*S(3.5*u);
        y += i == 0 ? 0 : 70*S(i*2.32) - 12*i + 30;
        double size = i == 0 ? 1.12 : .25 + .23*Hash(27*i);
        double r = size*(.19 + 1.13*Ease(0, 1, u));
        double phase = 4.64*t + i*6.97 - .54*S(t*1.79) + .14*i*t - .39;
        y += 12*C(phase)*r;
        Crane(x, y, r, phase, .28 + .13*S(i + t*.93));
    }
    void DriftToWater(double x, double y, double angle) {
        double age = t - Touch;
        if(age<0)y+=Drop();
        double length = Curve(4), roll = Curve(5);
        if (age >= 0) {
            double drift = 1 - Math.Exp(-age*.86);
            double bob = S(14*age)*Math.Exp(-3.7*age);
            x = WaterX(HitX - 11*drift + 8*age);
            y = WaterY(HitD + 6*age) + bob*12;
            angle += .14*bob + .6*drift + .11*S(age*1.8);
            length = 78*zoom;
            roll = L(roll, Tau + .5, drift) + .2*bob;
        }
        DrawLeaf(x, y, angle, length, roll, age);
    }
    void Follow() {
        double pan = Ease(13.1, 16.44, t);
        zoom = 1 + 1.58*Ease(13.1, 19.78, t);
        tilt = L(.292, .91, Ease(13.1, 17.85, t));
        axis = L(540, 346, Ease(13.3, 16.88, t));
        bankY = L(shore, 630 - 988*zoom*tilt, pan);
        waterTime = t - Touch;
        double u=Ease(15.75,17.40,clock);
        double mx=L(WaterX(303),MoonX,u);
        double my=L(WaterY(shore-162),MoonY,u);
        zoom=L(zoom,MoonR/120.0,u);
        tilt=L(tilt,1,u);
        axis=303-(mx-540)/zoom;
        bankY=my-(shore-162)*zoom*tilt;
        bankY+=Drop();
        ReflectLake();
    }
    void SpreadWaves(double x, double y) {
        for (int j = 0; j < 4; j++) {
            double age = waterTime - j*.205;
            if (age <= 0) continue;
            double r = Radius(age);
            double fade = Ease(0, .1, age)*Ease(4.4, .73, age);
            double gain = 1.23*fade/(1 + .38*j);
            int n = Math.Max(30, (int)(Tau*r*zoom/5));
            Wave(x, y, r, age, gain, n);
        }
    }
    void Moonlight(double u, double v, double wave, double seed,
                   double x, double y, int id, double light) {
        double dx = u - 303, dy = v - 162;
        double d = Math.Sqrt(dx*dx + dy*dy);
        double rim = Ease(124, 116, d);
        double maria = .52 + .23*S(dx*.052 + .5*S(dy/8))
                         +.25*C(dy*.0575 + S(dx*.043));
        double sparkle = Ease(.38, 1.68, wave);
        double aura = .37*Math.Exp(-Math.Abs(d - 120)/46);
        double path = Math.Exp(-Sq(dx/(30 + Math.Abs(dy)*.24)));
        path *= Ease(105, 157, Math.Abs(dy));
        double shine = .46 + .51*seed + .29*maria;
        shine += .47*Ease(86, 119, d) + sparkle*.55;
        double gain = rim*shine + aura + path*(.15 + sparkle*(.44 + .89*seed));
        Shine(x, y, rim, maria, sparkle, gain, id, seed, light);
    }
    void Render(double seconds) {
        clock = seconds;
        bounds=Scene;
        if (seconds < 17.4) {
            DrawScene(SceneTime(seconds));
            if(clock>=12.38)bounds=H;
            WindLetters();
            FallingLeaf();
        } else {
            Array.Clear(pixels, 0, pixels.Length);
        }
        if (seconds >= 15.5) Finale();
        if(clock<12.65)FadeShore();
        Halo();
        if (seconds < 13.76)
            DrawCode();
    }

    const double Pi = Math.PI, Tau = Math.PI*2;
    static double S(double x){return Math.Sin(x);}
    static double C(double x){return Math.Cos(x);}
    static double L(double a,double b,double f){return a+f*(b-a);}
    static double Sat(double f){return f<0?0:f>1?1:f;}
    static double Ease(double a,double b,double x){x=Sat((x-a)/(b-a));return x*x*(3-2*x);}
    static double Sq(double x){return x*x;}
    static double Hash(int n){
        uint x=unchecked((uint)n*747796405u+2891336453u);
        x=unchecked(((x>>((int)(x>>28)+4))^x)*277803737u);
        return ((x>>22)^x)/4294967296.0;
    }
    Random rng=new Random(12532);
    double R(){return rng.NextDouble();}
    double R(double a,double b){return L(a,b,R());}
    struct Vec{
        public double x,y,z;
        public Vec(double a,double b,double c){x=a;y=b;z=c;}
        public static Vec operator +(Vec a,Vec b){return new Vec(a.x+b.x,a.y+b.y,a.z+b.z);}
        public static Vec operator -(Vec a,Vec b){return new Vec(a.x-b.x,a.y-b.y,a.z-b.z);}
        public static Vec operator *(Vec a,double s){return new Vec(a.x*s,a.y*s,a.z*s);}
        public double Len(){return Math.Sqrt(x*x+y*y+z*z);}
    }
    static int RGB(double r,double g,double b){
        return (Math.Min(255,Math.Max(0,(int)r))<<16)|(Math.Min(255,Math.Max(0,(int)g))<<8)|Math.Min(255,Math.Max(0,(int)b));
    }
    static int Mix(int a,int b,double f){
        int m=(int)(256*Sat(f)),n=256-m;
        return (int)((((uint)(a&0xff00ff)*n+(uint)(b&0xff00ff)*m)>>8)&0xff00ff)
              |((((a&0xff00)*n+(b&0xff00)*m)>>8)&0xff00);
    }
    static int Mul(int p,double q){return RGB((p>>16)*q,((p>>8)&255)*q,(p&255)*q);}
    static int Add(int p,int c,double q){
        return RGB((p>>16)+(c>>16)*q,((p>>8)&255)+((c>>8)&255)*q,(p&255)+(c&255)*q);
    }
    const int W=1080,H=1920;
    const int Scene = 1306;
    int[] pixels = new int[W*H];
    float[] depth = new float[W*H];
    double t, yaw, ca, sa, focus, targetX, targetY, gust, shore;

    void Camera(){
        double pull=Ease(0,5,t);
        yaw=L(-.19,.09,Ease(0,15,t));
        ca=C(yaw);
        sa=S(yaw);
        focus=L(1400,1935,pull)-59*Ease(9,16,t);
        targetX=L(558,542,pull);
        targetY=L(942,868,pull);
        gust=Ease(6.8,8.7,t)*(1-Ease(10,13,t));
        shore=Project(new Vec(540,1320,0)).y;
    }

    // Return screen coordinates in x and y. Keep the perspective scale in z for sizing glyphs.
    Vec Project(Vec p){
        double x=p.x-540;
        double scale=1800/(focus-p.z*ca+x*sa);
        return new Vec(540+(540+x*ca+p.z*sa-targetX)*scale,
            646+(p.y-targetY)*scale,scale);
    }
    Vec Wind(Vec p){
        // Squaring the height keeps the roots still while the tips catch the gust.
        double h=Sat((1180-p.y)/680);
        double a=t*2.1+p.x*.005+p.z*.003+p.y*.006;
        double bend=h*h*(2.7*S(a)+gust*(17+6*S(1.68*a)));
        return new Vec(p.x+bend,p.y+.35*bend+1.84*h*S(a*.7),p.z);
    }

    MoonlitBloom(){
        ReadSource();
        BuildFont();
        Grow();
        PrepareFlight();
    }
    void DrawScene(double time){
        t=time;
        count=0;
        Array.Clear(pixels,0,pixels.Length);
        Array.Clear(depth,0,depth.Length);
        Camera();
        Night();
        Tree();
        Air(false);
        Birds();
        if(t<13.1){
            Lake();
            Air(true);
        }else{
            Air(true);
            Follow();
        }
    }
    readonly Bitmap output = new Bitmap(W,H,PixelFormat.Format32bppRgb);
    void Picture(string at){
        double seconds=double.Parse(at,CultureInfo.InvariantCulture);
        if(!(seconds>=0 && seconds<20))throw new ArgumentOutOfRangeException("at");
        Render(Math.Floor(seconds*30)/30);
        output.Save("p"+at+".png",ImageFormat.Png);
    }
    // Pipe raw frames straight to FFmpeg so only one output frame needs to be buffered.
    void Film(string clip){
        string path="ffmpeg.exe";
        string track = clip==null ? "-an " :
            "-ss 102.05 -i \""+Path.GetFullPath(clip)+"\" -map 0:v:0 -map 1:a:0 -af afade=t=out:st=19.69:d=0.31,afade=t=in:st=0:d=0.045 -c:a aac -b:a 256k ";
        string args="-hide_banner -loglevel error -y -f rawvideo -pix_fmt bgr0 -s 1080x1920 -r 30 -i pipe:0 "+
            track+"-t 20 -c:v libx264 -threads 4 -preset fast -crf 15 -pix_fmt yuv420p -movflags +faststart MoonlitBloom.mp4";
        using(Process proc=Process.Start(new ProcessStartInfo(path,args){UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true})){
            byte[] raw=new byte[W*H*4];
            using(var stream=proc.StandardInput.BaseStream){
                for(int i=0;i<600;i++){
                    Render(i/30.0);
                    var bits=output.LockBits(new Rectangle(0,0,W,H),ImageLockMode.ReadOnly,PixelFormat.Format32bppRgb);
                    Marshal.Copy(bits.Scan0,raw,0,raw.Length);
                    output.UnlockBits(bits);
                    stream.Write(raw,0,raw.Length);
                    if(i%30==29)Console.WriteLine((i+1)/30+" / 20 s");
                }
            }
            proc.WaitForExit();Environment.ExitCode=proc.ExitCode;
        }
    }
    static void Main(string[] args){
        MoonlitBloom scene = new MoonlitBloom();
        if(args.Length==0 || args[0]=="--silent")scene.Film(null);
        else if(args[0]=="--clip" && args.Length==2)scene.Film(args[1]);
        else foreach(string f in args)scene.Picture(f);
        scene.output.Dispose();
    }

    // ReadSource uses everything from Branch up to Dot as the film's alphabet.
    // Even the Portuguese comment in Grow contributes glyphs to the original frames.
    // It describes the main limbs as curves in world space. Each Limb point is (x, y, z, radius).
    struct Branch {
        public Vec a, b;
        public double r, q, phase;
        public bool root;
    }
    struct Flower {
        public Vec p;
        public double size, birth, spin, light;
        public bool early;
        public int color;
    }
    List<Branch> branches = new List<Branch>();
    List<Flower> flowers = new List<Flower>();
    void Limb(params double[] data) {
        Vec from = new Vec(data[0], data[1], data[2]);
        double r = data[3], seed = R(1, 5);
        for (int k = 4; k<data.Length; k += 4) {
            Vec to = new Vec(data[k], data[k + 1], data[k + 2]);
            double q = data[k + 3];
            Split(from, to, r, q, seed, 4);
            from = to; r = q;
        }

    }
    void Split(Vec a, Vec b, double r, double q, double seed, int level) {
        double len = (a - b).Len();
        if (level <= 0 || len < 7) {
            branches.Add(new Branch{a = a, b = b, r = r, q = q, phase = seed, root = a.y > 1150}); return;
        }
        Vec mid = (a + b)*.5 + new Vec(R(-1, 1), R(-1, 1), R(-1, 1))*(len*.070);
        double mr = (r + q)*R(.462, .555);
        Split(a, mid, r, mr, seed, level - 1);
        Split(mid, b, mr, q, seed, level - 1);
    }
    void Fork(Vec q, double a, double length, double radius, int level, Vec p) {
        double bend = R(-.52, .52);
        Twig(q, a + bend, length*R(.59, .86), radius*.68, level - 1);
        Twig(q, a+(R() > .5?1:-1)*R(.57, 1.32), length*R(.47, .83), radius*.58, level - 1);
        if (level > 1 && R() < .37)Twig((p + q)*.5, a - 1.2, length*.61, radius*.48, level - 1);
    }
    void Cluster(Vec p, double w, int n) {
        double birth = 2.93+(1190 - p.y)*.0043 + Math.Abs(p.x - 510)*.0042 + R(-.57, .65);
        double light = R(.16, .69) + .14*S(p.x/86) + .1*C(p.y/75);
        for (int i = 0; i<n; i++) {
            double az = Tau*R(), r = w*Math.Sqrt(R()), y = R(-.79, .67);
            Vec v = i == 0?p:p + new Vec(r*C(az), w*y, r*S(az));
            double l = Sat(light - .55*y + .10*S(az) + R(-.24, .24));
            int col = l < .48?Mix(0x68112f, 0xed3966, l/.48):Mix(0xed3966, 0xffc7c5, (l - .48)/.52);
            flowers.Add(new Flower{p = v, early = i == 0, size = R(2.6, 9.8), birth = birth + R(-.48, .47), spin = R(0, Tau), color = col, light = l});
        }
    }
    void Fans(double x, double y, double z, double a, double l, int n) {
        for (int i = 0; i<n; i++)
            Twig(new Vec(x, y, z), a + R(-.98, .98), l*R(.55, 1.12), R(2.2, 5.9), 3);
    }
    void Grow() {
        // Ramos principais desenhados pelo gesto da curva, em coordenadas de mundo.
        Limb(576, 1251, 0, 90, 563, 1193, 5, 63, 590, 1139, 0, 54, 579, 1080, 0, 53,
             516, 1030, 7, 49, 457, 984, 12, 42, 435, 934, 10, 36, 466, 895, 8, 33,
             559, 840, 5, 25, 624, 781, 2, 18, 656, 720, 18, 13, 632, 660, 28, 9, 661, 615, 28, 5, 703, 572, 22, 2, 736, 557, 13, .45);
        Limb(598, 1217, 23, 35, 608, 1140, 22, 22, 568, 1072, 33, 16, 495, 1039, 35, 12,
             459, 983, 40, 15, 453, 923, 39, 8, 523, 874, 17, 2);
        Limb(483, 1001, 3, 33, 428, 970, 12, 28, 398, 910, 13, 26, 339, 888, 12, 20,
             270, 895, 14, 16, 215, 853, 3, 10, 169, 846, 1, 5);
        Limb(336, 890, 0, 14, 342, 858, 3, 11, 304, 817, 7, 10, 238, 797, -3, 6, 194, 751, 1, 3);
        Limb(394, 920, -5, 16, 371, 862, -35, 13, 398, 798, -71, 9, 375, 735, -90, 5);
        Limb(493, 872, -8, 19, 494, 806, -9, 16, 456, 765, 6, 10, 449, 705, 17, 7, 400, 668, 9, 3);
        Limb(507, 1026, -10, 24, 570, 1010, -5, 21, 645, 937, -13, 19, 688, 925, -3, 15,
             732, 886, 5, 11, 816, 868, 16, 8, 863, 821, 19, 3);
        Limb(637, 943, -14, 12, 660, 869, 0, 9, 723, 791, 25, 6, 782, 784, 35, 4);
        Limb(559, 843, 3, 19, 607, 836, 5, 15, 703, 719, -3, 13, 787, 718, 5, 8, 857, 674, -15, 3);
        Limb(637, 704, 15, 11, 704, 667, 12, 10, 758, 609, 12, 7, 831, 585, 0, 3);
        Limb(655, 724, 10, 11, 594, 678, -12, 8, 540, 672, -27, 6, 505, 637, -23, 4);
        Limb(570, 1006, -14, 15, 675, 1001, -25, 10, 763, 954, -32, 7, 832, 959, -21, 4);
        for (int i = 0; i < 22; i++) {
            double d = R(-1, 1);
            Limb(574, 1167 + R(0, 58), R(-26, 26), R(13, 37),
                 579 + d*109, 1237 + R(-18, 10), R(-10, 39), R(9, 23),
                 584 + d*R(135, 244), 1258 + R(-8, 37), R(6, 28), R(2, 8),
                 569 + d*R(241, 299), 1299, R(-22, 30), 1);
        }
        Fans(169, 846, 3, -2.59, 56, 3); Fans(215, 853, 3, -1.16, 56, 2);
        Fans(270, 895, 14, 2.92, 66, 2); Fans(195, 753, 0, -2.75, 64, 3);
        Fans(303, 818, 6, -1.59, 74, 3); Fans(375, 735, -90, -1.98, 64, 3);
        Fans(455, 762, 7, -1.25, 68, 2); Fans(401, 668, 9, -2.39, 69, 3);
        Fans(505, 637, -23, -1.74, 70, 3); Fans(649, 627, 28, -1.84, 80, 3);
        Fans(758, 609, 12, -1.45, 74, 4); Fans(831, 585, 0, -.52, 46, 2);
        Fans(853, 678, -14, -.38, 72, 3); Fans(775, 722, 9, -.4, 61, 2);
        Fans(782, 784, 36, -1.12, 67, 3); Fans(862, 823, 19, -.35, 59, 3);
        Fans(832, 959, -21, -.21, 53, 2); Fans(718, 904, 5, -1.07, 41, 2);
        Limb(603, 838, 18, 9, 568, 772, 13, 6, 608, 742, 14, 4);
        Fans(608, 742, 14, -1.61, 69, 3);
        Limb(512, 1035, 12, 13, 488, 972, 14, 9, 504, 928, 9, 6, 566, 902, 21, 4);
        Fans(566, 902, 21, -.71, 46, 2);
        Fans(409, 901, 4, -2.75, 46, 1); Fans(506, 852, 8, -1.23, 50, 2);
        flowers.Sort((a, b)=>a.p.z.CompareTo(b.p.z));
    }
    void Bark(Branch b) {
        Vec a = Project(Wind(b.a)), p = Project(Wind(b.b));
        double r = Math.Max(1.5, b.r*.85*a.z), q = Math.Max(1.5, b.q*.85*p.z);
        double w = Math.Max(r, q) + 1;
        int left = Math.Max(0, (int)(Math.Min(a.x, p.x) - w));
        int right = Math.Min(W - 1, (int)(Math.Max(a.x, p.x) + w));
        int top = Math.Max(0, (int)(Math.Min(a.y, p.y) - w));
        int bottom = Math.Min(H - 1, (int)(Math.Max(a.y, p.y) + w));
        if (left>right||top>bottom)return;
        double dx = p.x - a.x, dy = p.y - a.y, len2 = dx*dx + dy*dy + .001;
        double z0 = 1800 - 1800/a.z;
        double dz = 1800/a.z - 1800/p.z;
        double bark = b.phase;
        for (int y = top; y<=bottom; y++)for (int x = left, i = y*W + x; x<=right; x++, i++) {
            double u = Sat(((x - a.x)*dx+(y - a.y)*dy)/len2);
            double radius = L(r, q, u);
            double vx = x - a.x - u*dx, vy = y - a.y - u*dy;
            double d2 = vx*vx + vy*vy;
            if (d2>Sq(radius + .6))continue;
            double normal = Math.Sqrt(Math.Max(0, radius*radius - d2));
            double z = z0 + dz*u + normal/a.z + 1250;
            if (z<depth[i])continue;
            double nx = vx/radius, ny = vy/radius;
            double lit = Sat(-.87*nx - .43*ny + .065);
            double grain = Hash(i)*.17;
            double ridge = Sq(S(.19*x + .04*y + 5*S(.015*y) + 2*nx));
            double light = .02 + .64*lit + .30*ridge + grain;
            if (b.root)light *= .71;
            if (normal<radius*.34)light += .21;
            int col = Mix(0x003c33, 0x48ffba, light);
            if (radius < 3)col = Mix(col, 0x5dffc1, .32);
            shape[i] = col;
            depth[i] = (float)z;
        }
    }
    void DrawBark(int y, double height, double arrival) {
        for (int x = 0; x<W; x += 6) {
            int id = y*W + x;
            double seed = Hash(id + 72);
            double span = Math.Abs(x - 544)/540.0;
            double age = t - arrival - .31*seed;
            age -= .76*span*Ease(.1, .4, height);
            age += .13*S(x*.031)*height;
            if (age<-.54)continue;
            int ink = Sample(x, y, 6, 8);
            if (ink == 0)continue;
            double drift = 1 - Ease(-.54, .02, age);
            double dx = x + 3 + drift*102*S(t*2 + id);
            double dy = y + 4 + drift*(61 + 96*seed);
            double a = (.79 + .57*seed)*(1 - drift);
            a *= 1 - .71*Ease(3.6, 7.24, t)*Ease(810, 435, y);
            double turn = .65*C(y*.013 + 1.4) + .13*S(x*.041);
            if (y < 715) turn *= .55;
            char letter = Code(id);
            Stamp(letter, dx, dy, .985, turn, ink, a);
        }
    }

    void OpenFlower(Flower flower, int id, double age, double seed, Vec p) {
        double wind = S(t*3 + flower.spin + p.x*.01);
        p.x += (.54 + 4.8*gust)*wind;
        p.y += .65*wind;
        Vec v = Project(p);
        int x = (int)v.x, y = (int)v.y;
        if (x < 2||x>=W - 2||y < 1||y>=bounds)return;
        if (depth[y*W + x]>3050 - 1800/v.z + 6)return;
        double drift = 1 - Ease(-1.46, .04, age);
        double u = drift*(121 + 139*seed);
        double dx = v.x + u*.56*S(id*2 + t*2.5);
        double dy = v.y + u*(.5 + .47*seed);
        double rot = flower.spin + .43*wind;
        double gain = (1 - drift)*L(.53, 1.12, seed);
        double l = Sat(flower.light + .18*S(x*.012 + y*.04) - .055);
        int ink = Mix(0x500624, 0xd52056, 2*l);
        ink = Mix(ink, 0xff93c4, 2*l - 1);
        if (age < 0) {
            Stamp(Code(id), dx, dy, 1.05, rot, ink, gain*.77);
        }else{
            double size = .74 + flower.size*.035;
            double turn = .48*S(rot) + .21*wind;
            Stamp(Code(id), dx, dy, size, turn, ink, gain);
        }
    }
    void Tree() {
        GrowTrunk();
        Bloom();
    }

    struct Dot { public float x, y, a; }
    readonly Dot[][] font = new Dot[128][];
    readonly int[] shape = new int[W*H];
    const int bw = W/4, bh = H/4;
    int[] bloom = new int[bw*bh*3], temp = new int[bw*bh*3];

    // Rasterize each printable character once. Stamp rotates and scales the cached
    // dots around the glyph's center, keeping the antialiased edges as opacity values.
    void BuildFont() {
        using(var tile = new Bitmap(16, 20))
        using(var g = Graphics.FromImage(tile))
        using(var f=new Font("Consolas",13,FontStyle.Bold,GraphicsUnit.Pixel)){
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            for (int ch = 33; ch < 127; ch++) {
                List<Dot> dots = new List<Dot>();
                g.Clear(Color.Black);
                g.DrawString(((char)ch).ToString(), f, Brushes.White, 1, 0);
                for (int y = 0; y < 20; y++)for (int x = 0; x < 16; x++) {
                    int l = tile.GetPixel(x, y).R;
                    if (l > 17)dots.Add(new Dot{x = x - 6.5f, y = y - 7.5f, a = l/255f});
                }
                font[ch] = dots.ToArray();
            }
        }
    }
    char Code(int id) {
        char c = source[id%source.Length];
        return c>32 && c<127?c:'*';
    }
    bool petalLayer;
    int Blend(int old, int color, double alpha) {
        if (!petalLayer)return Add(old, color, alpha);
        double k = Sat(alpha*.9);
        double a = 1 - k;
        return RGB((old>>16)*a+(color>>16)*k*1.23,
            (old>>8&255)*a+(color>>8&255)*k,
            (old&255)*a+(color&255)*k*1.07);
    }
    int bounds=Scene;
    void Stamp(char symbol, double x, double y, double size, double angle, int ink, double alpha) {
        if (alpha < .036||x<-9||x>W + 9||y < 0||y>=bounds)return;
        count++;
        double ca = C(angle)*size, sa = S(angle)*size;
        foreach (Dot p in font[symbol]) {
            double u = x + p.x*ca - p.y*sa, v = y + p.x*sa + p.y*ca;
            int i = (int)u, j = (int)v;
            if (i < 0||i>=W - 1||j < 0||j>=bounds - 1)continue;
            double du = u - i, dv = v - j, m = p.a*alpha;
            int k = i + j*W;
            pixels[k] = Blend(pixels[k], ink, m*(1 - du)*(1 - dv));
            pixels[k + 1] = Blend(pixels[k + 1], ink, m*du*(1 - dv));
            pixels[k + W] = Blend(pixels[k + W], ink, m*(1 - du)*dv);
            pixels[k + W + 1] = Blend(pixels[k + W + 1], ink, m*du*dv);
        }
    }

    int Sample(int x, int y, int w, int h) {
        int r = 0, g = 0, b = 0, n = 0;
        for (int j = 0; j<h; j++) {
            int start = (y + j)*W + x;
            for (int k = start; k<start + w; k++) {
                int c = shape[k];
                if (c == 0)continue;
                r += c>>16; g += c>>8&255; b += c&255; n++;
            }
        }
        if (n == 0)return 0;
        double f = Math.Min(1, n*3.7/(w*h))/n;
        return RGB(r*f, g*f, b*f);
    }
    void Stars(double fade) {
        for (int i = 0; i < 264; i++) {
            double x = W*Hash(i), y = Hash(i + 94)*910;
            double a = .17 + .17*S(i + t*1.54);
            Stamp(i%8==0?'+':'.',x,y,1.12,0,0x98eff6,a*fade);
        }
    }
    void Moon(double cx, double cy, double radius, double fade) {
        for (int j = -16; j <= 16; j++)for (int i = -22; i <= 22; i++) {
            int id = (j + 16)*45 + i + 22;
            double d = Math.Sqrt(Sq(i*6) + Sq(j*8));
            if (d>radius)continue;
            double seed = Hash(id*331);
            double age = t - 2.59 - 1.53*(j + 16)/32 - .52*seed;
            double sweep = Ease(-1, .3, age);
            double maria = .52 + .23*S(i*.31 + .5*S(j)) +.25*C(j*.46 + S(i*.26));
            double light = .34 + .29*seed + .24*maria;
            light += .51*Ease(radius - 16, radius, d);
            int c = Mix(0x53acc3, 0xe6fff9, maria);
            Stamp(Code(id), cx + i*6, cy + j*8-(1 - sweep)*112, 1.0, 0, c, light*sweep);
        }
        for (int i = 0; i < 86; i++) {
            double a = Tau*i/86;
            Stamp('.',cx+radius*C(a),cy+radius*S(a),1.22,a,0x93e8ff,fade*.83);
        }
    }
    void Mountains(double fade) {
        for (int i = 0; i < 180; i++) {
            double x = i*6, edge = Math.Abs(x - 540)/540;
            double crest = shore - 65 - 518*Math.Pow(edge, 3.4)
                -63*S(.031*x) - 23*C(x*.052) - 8*S(.48*x);
            for (double y = crest; y<shore - 9; y += 9) {
                double h = y - crest;
                double gain = (.29 + .62*Math.Exp(-h/55))*edge*edge;
                double shade = .51 + .55*Hash(i + 116*(int)h);
                Stamp(Code(i + 721*(int)h), x + 3, y, .89, 0, 0x54a7c3, fade*gain*shade);
            }
        }
    }
    void Lake() {
        double light = Ease(-.32, 1.2, t);
        int level = (int)shore;
        for (int row = 0; level + row*7<Scene; row++) {
            double y = level + row*7;
            for (int i = 0; i < 154; i++) {
                int x = 4 + i*7, id = row*154 + i;
                double seed = Hash(id);
                double wave = S(.052*x + t*1.86 + row*.47);
                double wobble = wave + S(2.45*row - t*.98);
                int u = (int)(x + wobble*(4 + row*.45));
                int v = (int)(level - 1 - row*24 - 14*wave);
                int tint = 0, n = 0;
                if (u > 3&&u<W - 4&&v > 5&&v<level - 3) {
                    for (int k = -3; k <= 3; k++) {
                        int c = pixels[(v + k%3)*W + u + k];
                        if (c > 0) {
                            tint = RGB(Math.Max(tint>>16, c>>16),
                                Math.Max(tint>>8&255, c>>8&255),
                                Math.Max(tint&255, c&255));
                            n++;
                        }
                    }
                }
                double band = Ease(0, 1.84, wobble);
                double alpha = (.15 + .23*band)*(.45 + .55*seed);
                int color = 0x3085ba;
                if (n > 0) {
                    color = Mix(tint, 0x244765, .14);
                    alpha += .82 + .70*band;
                }
                if (row < 2 && Math.Abs(x - 540) < 247) {
                    color = 0x2ebba3;
                    alpha += .39*seed;
                }
                char glyph="-~=._:~"[(id+row*3)%7];
                double tail = 1 - Ease(1220, 1306, y);
                Stamp(glyph, x, y, .98, 0, color, alpha*light*tail);
            }
        }
        Ring(370, shore + 94, 12.07);
        Ring(688, shore + 58, 12.41);

    }
    void Ring(double x, double y, double at) {
        double f = t - at;
        if (f < 0||f > 2.64)return;
        for (int j = 0; j < 2; j++) {
            double radius = 88*Math.Sqrt(f) - 24*j;
            if (radius < 2)continue;
            for (int i = 0; i < 45; i++) {
                double a = Tau*i/45;
                Stamp('-',x+radius*C(a),y+radius*.18*S(a),
                    .97, 0, 0x60eeeb, (1 - Ease(.2, 2.64, f))*.53);
            }
        }
    }
    // Blur the bright pixels at quarter resolution so the glow spreads beyond each glyph.
    void Halo() {
        Array.Clear(bloom, 0, bloom.Length);
        Parallel.For(0, bh, j=>{
            for (int y = j*4; y<Math.Min(j*4 + 4, H); y++)for (int x = 0, k = y*W; x<W; x++, k++) {
                int c = pixels[k], r = c>>16, g = (c>>8)&255, b = c&255;
                int q = (j*bw+(x>>2))*3;
                int m = Math.Max(0, Math.Max(r, g) - 50);
                bloom[q] += r*m; bloom[q + 1] += g*m; bloom[q + 2] += b*m;
            }
        });
        for (int pass = 0; pass < 3; pass++) {
            int radius = pass == 0?3:10, n = 2*radius + 1;
            Parallel.For(0, bh, j=>{
                for (int ch = 0; ch < 3; ch++) {
                    int a = j*bw*3 + ch, sum = 0;
                    for (int i = -radius; i<bw; i++) {
                        if (i + radius<bw) sum += bloom[a+(i + radius)*3];
                        if (i>radius)sum -= bloom[a+(i - radius - 1)*3];
                        if (i >= 0)temp[a + i*3] = sum/n;
                    }
                }
            });
            Parallel.For(0, bw, x=>{
                for (int ch = 0; ch < 3; ch++) {
                    int a = x*3 + ch, sum = 0;
                    for (int i = -radius; i<bh; i++) {
                        if (i + radius<bh)sum += temp[a+(i + radius)*bw*3];
                        if (i>radius)sum -= temp[a+(i - radius - 1)*bw*3];
                        if (i >= 0)bloom[a + i*bw*3] = sum/n;
                    }
                }
            });
            if (pass == 1)continue;
            int divisor = pass == 0?5050:3920;
            Parallel.For(0, H, y=>{
                for (int x = 0, k = y*W; x<W; x++, k++) {
                    int a = 3*((y>>2)*bw+(x>>2)), p = pixels[k];
                    pixels[k] = RGB((p>>16) + bloom[a]/divisor, (p>>8&255) + bloom[a + 1]/divisor, (p&255) + bloom[a + 2]/divisor);
                }
            });
        }
        var rect = new Rectangle(0, 0, W, H);
        var bits = output.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format32bppRgb);
        Marshal.Copy(pixels, 0, bits.Scan0, pixels.Length);
        output.UnlockBits(bits);
    }

    void Plume(double ax, double ay, double bx, double by, double radius, int c) {
        double dx = bx - ax, dy = by - ay, l = Math.Sqrt(dx*dx + dy*dy);
        if (l < .01)return;
        Oval((ax + bx)/2, (ay + by)/2, l*.54, radius, dx/l, dy/l, c, 1);
    }
    void Wing(double x, double y, double r, double phase, int side, double bank, int white, int gray) {
        // Let the wrist trail the elbow on the upstroke.
        double beat = S(phase);
        double sweep = .84*beat + side*bank;
        double hinge = .92*S(phase - .66) + side*bank;
        double ex = x + side*29*r*C(sweep) - 11*r, ey = y - 63*r*S(sweep);
        double hx = ex + side*30*r*C(hinge) + 13*r, hy = ey - 84*r*S(hinge);
        double flare = 1 - .19*C(phase);
        for (int i = 0; i <= 20; i++) {
            double u = i/20.0;
            double xx = L(ex, hx, u), yy = L(ey, hy, u);
            double length = (56 + 29*u)*r*flare;
            double angle = .63*u - .49;
            double a = xx + length*(.78 + .28*side*angle - .49*Sq(u));
            double b = yy - length*(S(hinge - .23)*u*.73 + .09*side);
            int tint = i < 5?Mix(gray, white, i*.04):Mix(0x0a1828, 0x3e4657, Hash(i));
            Plume(xx, yy, a, b, (9.3 - 3*u)*r, tint);
            Plume(xx, yy, L(xx, a, .49), L(yy, b, .49), 7*r, Mix(gray, white, .52 + .25*C(4*u)));
        }
        for (int i = 0; i <= 17; i++) {
            double u = i/17.0;
            double xx = L(x - 6*r, ex, u), yy = L(y, ey, u);
            Plume(xx, yy, xx+(48 + 16*S(Pi*u))*r, yy + 6*r*C(phase),
                  r*8, Mix(gray, white, .43 + .46*S(u*Pi)));
        }
        Plume(x - 9*r, y, ex, ey, r*6, white);
        Plume(ex, ey, hx, hy, r*4.5, white);
    }
    void Crane(double x, double y, double r, double phase, double bank) {
        double shade = Ease(277, 120, Math.Sqrt(Sq(x - 389) + Sq(y - 171)));
        int cream = Mix(0xffe4bf, 0x958ba0, shade), shadow = Mix(0x706579, 0x2a3145, shade), ink = 0x101a2a;
        Wing(x, y, r, phase, -1, bank, 0x9d9197, 0x3a3c50);
        // The outstretched legs and long neck keep the crane recognizable in silhouette.
        Plume(x + 20*r, y + 3*r, x + 129*r, y + 11*r, 1.74*r, ink);
        Plume(x + 16*r, y + 5*r, x + 117*r, y + 17*r, 1.4*r, ink);
        Plume(x + 11*r, y, x + 71*r, y + 4*r, 8*r, ink);
        Plume(x - 33*r, y - 4*r, x + 51*r, y + 2*r, r*13, Mix(0xdec4ae, 0x5f576b, shade));
        Plume(x - 31*r, y - 9*r, x + 52*r, y - 2*r, r*8, cream);
        for (int i = 0; i <= 42; i++) {
            double u = i/42.0;
            double px = x-(23 + 77*u)*r, py = y-(3 + 13*u + 4*S(Tau*u))*r;
            double w = r*(3.4 + 4*Sq(1 - u) + 2.6*Ease(.87, .99, u));
            Oval(px, py, w, w*.94, 1, 0, ink, 1);
            Oval(px, py - w*.5, w*.85, w*.37, 1, 0, cream, 1);
        }
        Oval(x - 102*r, y - 17*r, 9*r, 5.3*r, .99, -.1, ink, 1);
        Oval(x - 101*r, y - 21*r, 5.5*r, 2.45*r, 1, 0, 0xe44034, 1);
        Plume(x - 108*r, y - 17*r, x - 137*r, y - 14*r, 1.56*r, 0x7b4b36);
        Wing(x, y, r, phase, 1, bank, cream, shadow);
    }
    void DrawFlock() {
        for (int i = 0; i<W*580; i++)
            if (shape[i]>0)pixels[i] = 0;
        for (int y = 0; y < 580; y += 6) {
            for (int x = 0; x<W; x += 5) {
                int ink = Sample(x, y, 5, 6);
                if (ink == 0)continue;
                double intensity = (ink>>16)/255.0;
                double l = .49 + .91*intensity;
                double d = Sq(x - 310) + Sq(y - 165);
                l *= .13 + .87*Ease(112*112, 133*133, d);
                char c = Code(y*W + x);
                int color = Mix(0x5890eb, 0xffebc7, intensity);
                Stamp(c, x + 2, y + 3, .82, 0, color, l);
            }
        }
    }

    struct Flake {
        public Vec pos;
        public double start, radius, phase, drift, life, seed;
        public int col;
    }
    List<Flake> fall = new List<Flake>();
    void PrepareFlight() {
        int[] palette = {0xf83169, 0xff8fa6, 0xffacac, 0xff507a, 0xffd4c4, 0xefa3bf, 0xe6315f};
        for (int i = 0; i < 6900; i++) {
            Flower f = flowers[rng.Next(flowers.Count)];
            double start = i < 4100?R(5.80, 9.66):R(-4, 16);
            if (i < 4100)start += .94*(f.p.x - 450)/670;
            fall.Add(new Flake{pos = f.p, start = start, phase = R(0, Tau),
                radius = R(2, 6.6), col = palette[rng.Next(palette.Length)],
                drift = R(-1, 1), life = R(3.4, 6), seed = R()});
        }
    }
    void Drift(Flake f, double age, int i, bool near) {
        bool close = near;
        double life = age/f.life;
        bool rush = i < 4100;
        double omega = f.phase + age*(1.5 + f.seed);
        double lift = rush?1.0:.26;
        double a = age*(1.1 + f.seed*.5) + f.phase;
        double twist = Ease(0, 1.25, age);
        Vec p = f.pos;
        double drift = 78*f.drift + 64;
        p.x += age*drift + twist*(52 + 206*lift)*S(a);
        p.z += twist*(120 + 206*lift)*C(a);
        if (rush) {
            double wind = Ease(0, 2.35, age);
            p.y -= (470 + 520*f.seed)*wind;
            p.x -= 183*age*wind;
            p.x += 130*S(3.4*age + f.pos.x*.004)*wind;
            p.y += 46*age*age + twist*114*C(a);
        }else{
            p.y += age*(92 + 67*f.seed) + 32*S(a);
        }
        if (close)p.z += twist*(focus*.78 - p.z);
        if (p.z>focus - 140)return;
        Vec b = Project(p);
        double alpha = Ease(0, .4, age)*(1 - Ease(.64, 1, life));
        if (p.z>focus - 391)alpha *= Ease(130, 391, focus - p.z);
        if (!rush)alpha *= .09 + .74*Ease(3.4, 7, t);
        if (rush)alpha *= .84*(1 - .52*Ease(8.4, 10.3, t));
        if (rush && i%3 == 1)return;
        double r = f.radius*b.z*(rush?.86:.93);
        if (b.y>shore && !near)return;
        if (b.x<-r*3||b.x>W + r*3||b.y<-r*3||b.y>H + r*3)return;
        double rot = omega + .48*S(2.1*a);
        if (!rush)alpha *= Ease(4.3, 5.9, t);
        if (i%3 == 2 && !close)return;
        double gain = alpha*(.69 + .89*f.seed);
        double size = close?1.32:1.06;
        int ink = Mix(0xff1748, 0xff8caa, Hash(i + 99));
        Stamp(Code(i), b.x, b.y, size, rot, ink, gain);
    }
    void Impact(double x, double y, double at) {
        if (t<at - 3)return;
        double age = t - at;
        double angle = age < 0?2.3*S(2.5*age):age*.083;
        x += age < 0?110*S(age*2.1):8*age;
        y += age < 0?age*195 + 25*S(age*3):0;
        double alpha = Ease(-3, -2.4, age)*(1 - Ease(0, 1.4, age));
        Stamp('*',x,y,1.65,angle,0xff5b96,alpha);
    }
    void Oval(double x, double y, double a, double b, double c, double s, int color, double opacity) {
        double r = Math.Max(a, b) + 1;
        if (x + r < 0||x - r>=W||y + r < 0||y - r>=H || b < .12)return;
        int left = Math.Max(0, (int)(x - r)), right = Math.Min(W - 1, (int)(x + r));
        int top = Math.Max(0, (int)(y - r)), bottom = Math.Min(H - 1, (int)(y + r));
        double ia = 1/(a*a), ib = 1/(b*b);
        for (int j = top; j<=bottom; j++)for (int i = left, k = j*W + i; i<=right; i++, k++) {
            double u = (i - x)*c+(j - y)*s, v = (j - y)*c-(i - x)*s;
            double d = u*u*ia + v*v*ib;
            if (d > 1.18)continue;
            shape[k] = Mix(shape[k], color, opacity*Sat((1.18 - d)*(1.8 + .5*b)));
        }
    }

    // Leaf keyframes store scene time, x, y, angle, apparent length and roll.
    // SceneTime maps the final keyframe at 16 to the impact at 15 seconds of film.
    readonly double[, ] path = {
        {11.85, 845, 572, -.72, 32, .3},
        {12.32, 856, 582, -.6, 48, .5},
        {12.88, 896, 727, -2.3, 83, 1.16},
        {13.39, 696, 780, -3.32, 155, 2.45},
        {13.98, 334, 667, -3.76, 265, 3.23},
        {14.46, 381, 556, -3.37, 358, 3.73},
        {15.07, 682, 590, -2.63, 278, 5.42},
        {15.54, 699, 624, -2.5, 175, 6.25},
        {15.82, 609, 686, -3.01, 143, 6.72},
        {16.00, 570, 814, -3.43, 127, 6.96}
    };
    // Estimate tangents from neighboring keyframes, accounting for uneven time gaps.
    // Cubic Hermite interpolation then carries the leaf smoothly through each pose.
    double Curve(int c) {
        int i = 0, n = path.GetLength(0) - 1;
        while (i<n - 1 && path[i + 1, 0]<t)i++;
        int a = Math.Max(0, i - 1), b = Math.Min(n, i + 2);
        double h = path[i + 1, 0]-path[i, 0];
        double u = Sat((t - path[i, 0])/h);
        double p = path[i, c], q = path[i + 1, c];
        double m = (q - path[a, c])*h/(path[i + 1, 0]-path[a, 0]);
        double k = (path[b, c]-p)*h/(path[b, 0]-path[i, 0]);
        return L(p, q, u*u*(3 - 2*u)) + u*(1 - u)*((1 - u)*m - u*k);
    }
    void DrawLeaf(double x, double y, double angle, double length, double roll, double age) {
        double alpha = Ease(11.85, 12.32, t);
        double tiltY = L(1, tilt, Ease(15.81, 16.1, t));
        double glitter = Ease(14.9, 15.99, t);
        if (glitter > 0) {
            double d = Math.Max(-age, 0);
            Blade(x, y + 9 + 880*d, length, angle, roll, tiltY,
                  .48*glitter*Math.Exp(-Math.Max(age, 0)*4), true);
        }
        Blade(x, y, length, angle, roll, tiltY, alpha, false);
    }

    // Bend the leaf around its central vein and draw the smaller veins across the blade.
    void Blade(double x, double y, double length, double angle,
               double roll, double pitch, double alpha, bool mirror) {
        if (alpha < .03)return;
        double cc = C(angle), ss = S(angle);
        const int N = 62;
        double body = length*.86;
        double opacity = alpha*L(.05, .83, Ease(30, 354, length));
        opacity *= .57 + .43*Math.Abs(C(roll));
        double size = L(.6, 1.06, Ease(46, 268, length));
        for (int i = -10; i<=N; i++) {
            double u = i/(double)N;
            double w = Math.Pow(Math.Max(0, S(Pi*u)), .88);
            double width = w*(.221 - .056*u);
            int rows = (int)(width*N);
            for (int j = -rows; j<=rows; j++) {
                double v = j/(double)N;
                double edge = Math.Abs(v)/(width + .001);
                double curl = .065*S(u*4.32 - .46) - .056*Sq(u);
                double rib = .044*S(u*5) - .135*u*u;
                double z = rib + .62*Math.Abs(v) - .25*v*S(u*7);
                double h = curl + v*C(roll) - z*S(roll);
                double depth = v*S(roll) + z*C(roll);
                double scale = body/(1 - depth*length/945);
                double a = u - .465 + .017*edge*S(5*u);
                double px = x + scale*(a*cc - h*ss);
                double py = (a*ss + h*cc)*scale*pitch;
                if (mirror) {
                    py = -py*.61;
                    px += S(py*.29 + t*5)*8;
                }
                double vein = Math.Abs(S((u - .54*Math.Abs(v)) * Pi*9));
                double rim = Ease(.73, .99, edge);
                double sun = .5 + .5*S(4.6*u + roll*1.62 + v*8);
                double light = .25 + .31*sun + .39*rim + .12*Hash(i + 739*j);
                if (j > 0)light -= .21;
                if (vein < .23)light += .19;
                int ink = Mix(0xa30743, 0xff1040, light*2);
                ink = Mix(ink, 0xff8a78, 2*light - 1);
                if (j == 0)ink = Mix(0xff8b57, 0xfff0ad, .68 + .3*S(u*7));
                if (i < 0)ink = Mix(0xc97030, 0xffcd73, 1 + i*.085);
                if (mirror)ink = Mix(ink, 0x275a83, .37);
                char glyph=j==0?'=':edge>.88?'+':Code(43*i+764+j*13);
                double gain = j == 0?1.64:.73 + .38*sun;
                if (j == 0)gain *= 1 + .74*Ease(287, 124, length);
                double density = j == 0?.92:.86 + .31*Sat(length/240);
                Stamp(glyph, px, y + py, size, angle + .18*u, ink,
                      gain*opacity*density);
            }
        }
    }

    const double Touch = 16.0;
    double zoom, tilt, axis, bankY, waterTime;
    int[] bank = new int[W*H];
    const double HitX = 394, HitD = 1083;
    double WaterX(double x) { return 540+(x - axis)*zoom; }
    double WaterY(double d) { return bankY + d*zoom*tilt; }

    void ReflectLake() {
        // Keep the previous view in bank so the lake can sample it as the camera tilts.
        int[] old = bank; bank = pixels; pixels = old;
        Array.Clear(pixels, 0, pixels.Length);
        if (bankY > 0)MoveBank();
        // Save the wide shot for a short crossfade into the close-up reflection.
        if (t < 13.54) {
            Lake();
            Array.Copy(pixels, intro, pixels.Length);
            Array.Clear(pixels, (int)bankY*W, pixels.Length-(int)bankY*W);
        }
        bounds=H;
        Reflection();
        if (waterTime > 0)Ripples();
        if (t < 14.46) {
            Ring(WaterX(370), WaterY(320), 12.07);
            Ring(WaterX(688), WaterY(198), 12.41);
            if (t < 13.54) {
                double k = Ease(13.1, 13.54, t);
                for (int i = (int)bankY*W; i<W*Scene; i++)
                    pixels[i] = Mix(intro[i], pixels[i], k);
            }
        }
    }
    readonly int[] intro = new int[W*H];
    void MoveBank() {
        double gain = 1 - .8*Ease(13.3, 15.42, t);
        for (int y = 0; y<bankY; y++) {
            double v = shore+(y - bankY)/zoom;
            if (v < 0)continue;
            int row = (int)v*W;
            for (int x = 0; x<W; x++) {
                double u = axis+(x - 540)/zoom;
                if (u < 0||u>=W - 1)continue;
                int i = row+(int)u;
                int c = Mix(bank[i], bank[i + 1], u-(int)u);
                int b = Mix(bank[i + W], bank[i + W + 1], u-(int)u);
                pixels[y*W + x] = Mul(Mix(c, b, v-(int)v), gain);
            }
        }
    }

    // A passing ripple shifts where each reflection samples the scene.
    double Swell(double r) {
        if (waterTime <= 0)return 0;
        double front = Radius(waterTime);
        double f = front - r;
        double env = Ease(-14, 8, f)*Ease(155, 35, f);
        return S(.125*f + .00029*f*f)*env*12/(.65 + waterTime);
    }
    double Radius(double a) {return 150*a/(1 + .069*a);}
    int Foliage(double u, double v) {
        int x = (int)u, y = (int)v;
        if (x < 6||x>=W - 6||y < 6||y>=shore - 3)return 0;
        int r = 0, g = 0, b = 0;
        for (int j = -4; j <= 4; j += 2)
            for (int i = -4; i <= 4; i += 2) {
                int c = bank[(y + j)*W + x + i];
                r = Math.Max(r, c>>16);
                g = Math.Max(g, c>>8&255);
                b = Math.Max(b, c&255);
            }
        return RGB(r, g, b);
    }

    void Shine(double x,double y,double rim,double maria,double sparkle,double gain,int id,double seed,double light) {
        if (gain < .05)return;
        int ink = Mix(0x387d9f, 0xb5edff, .15 + .72*rim + .43*sparkle);
        if (rim > .15)ink = Mix(0x4286a1, 0xfff9e1, maria*.78 + sparkle*.36);
        char c=".-~:=+*o#@"[(int)(9*Sat(seed*.64+.42*sparkle))];
        if (rim > .2 && id%3!=0)c = Code(id);
        Stamp(c, x, y, 1.05, 0, ink, light*gain);
    }

    void Reflection() {
        double reveal = Ease(13.1, 14.58, t);
        double moon = Ease(14.25, 16.95, t);
        double dim = 1 - .65*Ease(14.1, 16.4, t);
        for (int j = 0; j<H; j += 7) {
            if (j + 7<bankY)continue;
            for (int i = 0; i < 154; i++) {
                double x = 4 + 7*i, y = j + 2;
                if (y<bankY)continue;
                int id = 154*j + i;
                double seed = Hash(id + 23);
                // Undo the camera transform so the ripple stays centered on the impact
                // even as the camera moves and the projected circle becomes an ellipse.
                double u = axis+(x - 540)/zoom;
                double d = (y - bankY)/(zoom*tilt);
                double dx = u - HitX, dy = d - HitD;
                double r = Math.Sqrt(dx*dx + dy*dy);
                double bend = Swell(r);
                double track = Ease(13.1, 14.75, t)*Ease(17.8, 16, t);
                double phase = 1.81*S(.012*u + .037*d + t*.49) + .83*C(d*.34 + t*.4);
                double a = S(u*.035 + d*.18 + t*1.33 + phase);
                double b = C(d*.38 - t*1.1 + .66*S(.025*u) + .9*S(.081*d));
                double wave = a + b + .53*S(d*.225 - u*.064 + t*2.4);
                double calm = C(y*.21 - u*.027 + t*1.45) + S(y*.12 + .042*u - t);
                wave = L(wave, calm, track*.86);
                double chop = .68 + .32*C(.034*u + .006*d);
                double shift = L(6 + d*.011, 7.5, moon)*chop;
                u += wave*shift + bend*dx/(r + .01);
                double v = shore - d + shift*(.39*wave + .37*b*(1 - track));
                v -= bend*dy*1.8/(r + .01);
                double shine = Ease(.34, 1.93, wave);
                double gain = (.14 + .51*shine)*(.35 + .65*seed);
                double far = L(1, Ease(0, 47, d), reveal);
                double tail = L(Ease(1306, 1220, y), 1, reveal);
                double opacity = tail*(1 - .46*Ease(1290, H, y));
                int c = Foliage(u, v);
                int ink = 0x2a709c;
                double band = Sq((x - 540)/540);
                if (c > 0) {
                    ink = Mix(c, 0x14283c, .21);
                    gain += (.75 + .95*shine)*dim;
                }
                if (d < 37&&Math.Abs(u - 540) < 247) {
                    ink = 0x2ebba3;
                    gain += .33*seed;
                }
                if (v < 297 && Math.Abs(u - 303) < 147)gain *= 1 - moon;
                gain += reveal*(.12 + .39*shine)*far;
                gain *= 1 - .48*band;
                if (r < 95 && waterTime > 0)gain += .22*Math.Exp(-waterTime);
                char glyph="-~=._:~"[(id+j*19/7)%7];
                Stamp(glyph, x, y, 1.04, 0, ink, gain*opacity);
                if (moon > 0)Moonlight(u, v, wave, seed, x, y, id, moon*opacity);
            }
        }
        Drifting();
    }
    void Drifting() {
        double a = Ease(14.65, 16.7, t);
        if (a == 0)return;
        for (int i = 0; i < 185; i++) {
            double x = 66 + 583*Hash(3*i + 777) + 2.5*(t - 16);
            double d = 539 + 885*Hash(i);
            if (Sq(x - 310) + Sq(d - 950)<Sq(161))continue;
            double size = Hash(173*i + 27);
            double u = WaterX(x) + 6*S(i + t*.87);
            double v = WaterY(d) + 2*S(.6*i + 1.4*t);
            double rot = 4*i + .37*S(t + i);
            double alpha = (.24 + .69*size)*a;
            if (i%3!=0) {
                Stamp(i%2==0?'+':'.',u,v,1.23,rot,0xa4edff,alpha);
                continue;
            }
            int color = Mix(0xef236b, 0xffbeb5, size);
            for (int k = 0; k < 2 + size*3; k++)
                Stamp("o)/*("[k],u+k*2.7*C(rot),v+2*k*S(rot),
                      .73 + .44*size, rot, color, alpha);
        }
    }
    void Wave(double x, double y, double r, double age, double gain, int n) {
        for (int i = 0; i<n; i++) {
            double a = i*Tau/n;
            double l = .76 + .27*C(a*3 + age) + .2*S(23*a) + .17*C(46*a + age);
            double rr = zoom*r + .95*S(11*a + age);
            double u = x + rr*C(a), v = y + rr*tilt*S(a);
            double turn = Math.Atan2(tilt*C(a), -S(a));
            int color = Mix(0x70e4ff, 0xffadc2, .82*Sq(C(a))*Math.Exp(-age));
            Stamp(i%4==0?'~':'=',u,v,1.1,turn,color,gain*l);
            Stamp('-',u+6*C(a),v+6*S(a),1,turn,0x7dc8ff,gain*.7*l);
        }
    }
    void Droplets(double x, double y) {
        // Small ripples follow the leaf as it drifts away from the impact point.
        for (int j = 0; j < 3; j++) {
            double a = waterTime - 1.16 - j*.98;
            if (a < 0||a > 2.16)continue;
            double r = 45 + 48*a;
            double k = .61*Ease(0, .32, a)*Ease(2.16, .36, a);
            double cx = x + zoom*(8*waterTime - 11);
            double cy = y + zoom*tilt*6*waterTime;
            for (int i = 0; i < 120; i++) {
                double p = Tau*i/120;
                Stamp('-',cx+r*C(p),cy+.49*r*S(p),1,.46*C(p),
                      0x8ecddd, k*Sq(S(p + .49)));
            }
        }
        // Droplets arc back to the surface after the splash.
        for (int i = 0; i < 24; i++) {
            double speed = 160 + 320*Hash(i + 382);
            double age = waterTime - i*.003;
            double height = age*(speed - 855*age);
            if (age < 0||height < 0)continue;
            double a = 2.4*i;
            double r = age*(117 + 268*Hash(i*3));
            Stamp(i%3==0?'o':'+',x+r*C(a),y+r*tilt*S(a)-height,
                1.08, a, 0xc2faff, 1.3*Ease(0, 18, height));
        }
    }

    string[] lines;
    int count;
    string source;
    // The editor needs the original line breaks and indentation. The scene uses a
    // second version with whitespace removed so every index yields a visible glyph.
    void ReadSource(){
        Stream data = typeof(MoonlitBloom).Assembly.GetManifestResourceStream("MoonlitBloom.cs");
        if(data==null)data=File.OpenRead(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"MoonlitBloom.cs"));
        using(var reader=new StreamReader(data)){
            string text=reader.ReadToEnd().Replace("\r","");
            lines=text.Split('\n');
            int a=text.IndexOf("    struct Branch {");
            int b=text.IndexOf("    struct Dot {");
            string tree=text.Substring(a,b-a);
            source=Regex.Replace(tree,@"\s+","");
        }
        for(int i=0;i<methods.Length;i++){
            int start=Array.FindIndex(lines,line=>line.TrimStart().Replace("static ","").StartsWith("void "+methods[i]+"("));
            if(start<0)throw new InvalidDataException(methods[i]);
            starts[i]=start;
        }
        PrepareLetters();
    }
    readonly string[] methods={"GrowTrunk","Bloom","Birds","FallingLeaf","Ripples"};
    readonly int[] starts=new int[5];
    readonly Regex tokens=new Regex(@"//.*|0x[0-9a-fA-F]+|[A-Za-z_]\w*|\d+(?:\.\d*)?|\.\d+|\s+|.",RegexOptions.Compiled);

    void Draw(Graphics g,Font font,string str,float x,float y,int rgb,double v){
        using(Brush b=new SolidBrush(Color.FromArgb((int)(255*v),Color.FromArgb(rgb))))
            g.DrawString(str,font,b,x,y,StringFormat.GenericTypographic);
    }
    void Spark(double x, double y, int color, double power) {
        int i = (int)x, j = (int)y;
        if(i<0 || i>=W-1 || j<0 || j>=H-1)return;
        int k = j*W + i;
        double a=x-i, b=y-j;
        pixels[k] = Add(pixels[k],color,power*(1-a)*(1-b));
        pixels[k+1] = Add(pixels[k+1],color,power*a*(1-b));
        pixels[k+W] = Add(pixels[k+W],color,power*(1-a)*b);
        pixels[k+W+1] = Add(pixels[k+W+1],color,power*a*b);
    }
    double clock;
    const double LoveAt=18.0, MeAt=18.40;
    const double MoonX=412, MoonY=818, MoonR=108;
    // Retime the scene to the chorus. The editor and final lettering still use film time.
    double SceneTime(double seconds){
        if(seconds<11.85)return seconds;
        if(seconds<=15.0)return L(11.85,16,(seconds-11.85)/3.15);
        return 16+(seconds-15)*1.12;
    }
    // Draw the editor from scratch using the source lines and their actual line numbers.
    static Color Ink(int c) { return Color.FromArgb(255,Color.FromArgb(c)); }
    static void Box(Graphics g,int c,float x,float y,float w,float h,float r=0) {
        using(var b=new SolidBrush(Ink(c))){
            if(r<=0){g.FillRectangle(b,x,y,w,h);return;}
            using(var p=new System.Drawing.Drawing2D.GraphicsPath()){
                float d=2*r;
                p.AddArc(x,y,d,d,180,90);
                p.AddArc(x+w-d,y,d,d,270,90);
                p.AddArc(x+w-d,y+h-d,d,d,0,90);
                p.AddArc(x,y+h-d,d,d,90,90);
                p.CloseFigure();
                g.FillPath(b,p);
            }
        }
    }
    static void Disk(Graphics g,int c,float x,float y,float r) {
        using(var b=new SolidBrush(Ink(c)))g.FillEllipse(b,x-r,y-r,2*r,2*r);
    }
    static void Stroke(Graphics g,int c,float w,params float[] coords){
        PointF[] p=new PointF[coords.Length/2];
        for(int i=0;i<p.Length;i++)p[i]=new PointF(coords[2*i],coords[2*i+1]);
        using(var pen=new Pen(Ink(c),w)){
            pen.LineJoin=System.Drawing.Drawing2D.LineJoin.Round;
            pen.StartCap=pen.EndCap=System.Drawing.Drawing2D.LineCap.Round;
            g.DrawLines(pen,p);
        }
    }
    static void Polygon(Graphics g,int c,params float[] coords){
        PointF[] p=new PointF[coords.Length/2];
        for(int i=0;i<p.Length;i++)p[i]=new PointF(coords[2*i],coords[2*i+1]);
        using(var b=new SolidBrush(Ink(c)))g.FillPolygon(b,p);
    }

    static void RunIcon(Graphics g,float x,float y,float r){
        Polygon(g,0x5fc479,x,y-r,x+r*1.63f,y,x,y+r);
    }
    void Toolbar(Graphics g) {
        Box(g,0x191b20,0,0,W,78);
        // Project monogram and active file tab.
        Polygon(g,0xf32770,22,25,38,10,75,23,64,61,31,67);
        Polygon(g,0xff823e,22,25,38,10,49,30,27,51);
        Polygon(g,0x9955f7,26,48,75,23,67,58,31,67);
        Box(g,0x0c0c0f,28,19,40,40);
        using(var logo=new Font("Arial",20,FontStyle.Bold,GraphicsUnit.Pixel))
            Draw(g,logo,"RD",31,20,0xffffff,1);
        Box(g,0xffffff,32,51,16,3);
        Box(g,0x101115,96,2,347,75,7);
        Box(g,0x7298ef,96,73,347,5,2);
        using(var cs=new Font("Segoe UI",25,FontStyle.Bold,GraphicsUnit.Pixel))
            Draw(g,cs,"C#",117,20,0x6bc78a,1);
        using(var label=new Font("Segoe UI",26,GraphicsUnit.Pixel))
            Draw(g,label,"MoonlitBloom.cs",171,19,0xe0e3eb,1);
        Stroke(g,0x93969e,2,401,32,414,45);
        Stroke(g,0x93969e,2,401,45,414,32);
        // Run configuration.
        using(var label=new Font("Segoe UI",23,GraphicsUnit.Pixel))
            Draw(g,label,"MoonlitBloom",610,22,0xc6c9d0,1);
        Stroke(g,0xa6abb5,2.4f,777,36,784,43,791,36);
        RunIcon(g,833,39,13);
        int green=0x61c576;
        for(int h=-1;h<=1;h++){
            Stroke(g,green,2.4f,888,40+h*7,912,40+h*7);
        }
        Stroke(g,green,2.4f,894,26,900,33,906,26);
        Box(g,green,892,30,16,21,7);
        Box(g,0x191b20,895,33,10,15,4);
        Stroke(g,green,2,900,39,900,49);
        Box(g,0xe26161,951,28,22,22,4);
        for(int j=-1;j<=1;j++)Disk(g,0xbec1c7,1035,39+j*9,2.45f);
        Box(g,0x45474d,0,0,W,1);
    }
    int Syntax(string token,bool call,bool declaration){
        if(token.StartsWith("//"))return 0x868d97;
        if(char.IsDigit(token[0]) || (token[0]=='.' && token.Length>1))return 0x43c4c9;
        switch(token){
            case "void": case "int": case "double": case "class": case "sealed":
            case "return": case "true": case "false": case "for": case "in":
            case "using": case "static": case "foreach": case "if": case "new":
                return 0xff995c;
            case "Branch": case "MoonlitBloom": case "System": case "Array":
                return 0x73d4bc;
            case "HitX": case "HitD": case "Count": case "Length":
            case "flowers": case "shape": case "branches": case "t": case "petalLayer":
                return 0xc497e5;
        }
        if(call)return declaration?0x67a9fa:0x92bfff;
        return char.IsLetter(token[0])?0xe0e3ec:0xb4bcc8;
    }
    readonly double[] cuts={0,3.62,7.7,11.84,14.94,16.96};
    int PartAt(double seconds){
        int part=0;
        while(part<4 && seconds>=cuts[part+1])part++;
        return part;
    }
    double FocusAt(double seconds){
        int part=PartAt(seconds);
        double f=Sat((seconds-cuts[part])/(cuts[part+1]-cuts[part]));
        int end=part==4?starts[4]+5:starts[part+1];
        double raw=L(starts[part],end,f);
        double row=Math.Floor(raw);
        return row+Ease(.21,.79,raw-row);
    }
    string Inline(int index,int active){
        if(index>active || active-index>5)return null;
        int p=0;
        while(p<4 && index>=starts[p+1])p++;
        int row=index-starts[p];
        var ci=CultureInfo.InvariantCulture;
        if(p==0 && row==2)return "Count: "+branches.Count.ToString("N0",ci);
        if(p==1 && row==2)return "Count: "+flowers.Count.ToString("N0",ci);
        if(p==2 && row==1)return "t: "+t.ToString("0.00",ci);
        if(p==2 && row==4)return "7 iterations";
        if(p==3 && row==2)return string.Format(ci,"({0:0}, {1:0})",Curve(1),Curve(2));
        if(p==3 && row==3)return Curve(3).ToString("0.00",ci)+" rad";
        if(p==4 && row==1)return WaterX(HitX).ToString("0.0",ci);
        if(p==4 && row==2)return WaterY(HitD).ToString("0.0",ci);
        return null;
    }
    void StatusBar(Graphics g,int section){
        Box(g,0x191b20,0,554,W,60);
        Box(g,0x414349,0,554,W,1);
        using(var small=new Font("Segoe UI",22,GraphicsUnit.Pixel))
        using(var type=new Font("Segoe UI",18,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var code=new Font("Consolas",21,GraphicsUnit.Pixel)){
            Disk(g,0x426a9c,39,584,13);
            Draw(g,type,"C",33,571,0xcee2ff,1);
            Draw(g,small,"MoonlitBloom",64,568,0xbec3ce,1);
            Stroke(g,0x898d94,2,222,578,228,584,222,590);
            Disk(g,0x755996,257,584,13);
            Draw(g,type,"m",249,569,0xf4deff,1);
            Draw(g,small,methods[section]+"()",281,568,0xd8dbe1,1);
            int frame=(int)Math.Round(clock*30);
            Draw(g,code,"frame "+(frame+1).ToString("000")+"/600",526,572,0xb0b6c2,1);
            Box(g,0x494d55,700,582,113,5,2);
            Box(g,0x689df6,700,582,Math.Max(5,113*frame/599f),5,2);
            string stats=count.ToString("N0",CultureInfo.InvariantCulture)+" glyphs";
            Draw(g,code,stats,1039-11.56f*stats.Length,572,0xb0b6c2,1);
        }
    }

    // Freeze the scroll just before the wind lifts the letters. WindLetters uses
    // the same row and column spacing to start each glyph at its on-screen position.
    void DrawCode(){
        double line=FocusAt(Math.Min(clock,Freeze));
        int active=(int)Math.Floor(line+.5);
        int section=0;
        while(section<4 && active>=starts[section+1])section++;
        const int step=43;
        const float pitch=17.05f;
        using(var panel=new Bitmap(W,H-Scene,PixelFormat.Format32bppRgb))
        using(var g=Graphics.FromImage(panel))
        using(var text=new Font("Consolas",31,GraphicsUnit.Pixel))
        using(var hint=new Font("Consolas",23,GraphicsUnit.Pixel))
        using(var digits=new Font("Consolas",24,GraphicsUnit.Pixel)){
            g.Clear(Ink(0x101115));
            g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.SetClip(new Rectangle(0,78,W,476));
            float cursorY=316+(float)((active-line)*step);
            if(lines[active].Length>0) Box(g,0x1b212a,0,cursorY-step*.5f,W,step);
            Box(g,0x282a30,100,78,1,476);
            Box(g,0x282a30,1058,78,1,476);
            Box(g,0x41454d,1062,91+241*(float)clock/17,13,139,5);
            for(int index=active-6;index<=active+6;index++){
                if(index<0 || index>=lines.Length)continue;
                float y=316+(float)((index-line)*step);
                bool current=index==active;
                int n=index+1;
                string row=lines[index].TrimEnd();
                string letters=row.TrimStart();
                int indent=(row.Length-letters.Length)/4;
                bool head=letters.StartsWith("void ");
                double alpha=.52+.48*Ease(5.8,3.1,Math.Abs(line-index));
                Draw(g,digits,n.ToString().PadLeft(3),11,y-14,current?0xf3f5fb:0x858995,alpha);
                if(head){
                    Stroke(g,0x9197a1,2.1f,69,y-3,76,y+4,83,y-3);
                }
                if(letters.Length==0)continue;
                float start=124+Math.Max(0,indent-1)*48;
                if(indent>1)Box(g,0x3d4149,124,y-step*.5f,1,step+1);
                foreach(Match m in tokens.Matches(letters)){
                    if(m.Value[0]==' ')continue;
                    int next=m.Index+m.Length;
                    bool call=next<letters.Length && letters[next]=='(';
                    int ink=Syntax(m.Value,call,head);
                    Draw(g,text,m.Value,start+pitch*m.Index,y-18,ink,alpha);
                }
                float x=start+pitch*letters.Length;
                if(current && Math.Abs(line-index)<.43)
                    Box(g,0xe1e3eb,x+2,y-16,2.4f,33);
                string value=Inline(index,active);
                if(value!=null && x+value.Length*12.65f+28<1047){
                    Draw(g,hint,value,x+25,y-13,0x919bad,.94);
                }
            }
            g.ResetClip();
            Toolbar(g);
            StatusBar(g,section);
            if(clock>11.8){
                g.Flush();
                Dissolve(panel);
            }else using(var surface=Graphics.FromImage(output))surface.DrawImageUnscaled(panel,0,Scene);
        }
    }
    // Offset the leaf as the lake expands into the space left by the editor.
    double Drop(){
        return 239*Ease(12.8,15.32,clock)*Ease(17.4,15.93,clock);
    }
    // Both Dissolve and WindLetters use this timestamp to hand each glyph
    // from the fading editor to the moving scene as the gust crosses the panel.
    double Release(double x,double y){
        return 12.46+.57*x/W+.33*(H-y)/(H-Scene)+.08*S(y*.018+x*.012);
    }
    const double Freeze=12.69;
    void WindLetters(){
        if(clock<12.38||clock>15.08)return;
        double line=FocusAt(Freeze);
        int focusLine=(int)Math.Floor(line+.5);
        double leafX=Curve(1),leafY=Curve(2)+Drop();
        for(int i=focusLine-5;i<=focusLine+5;i++){
            string row=lines[i].TrimStart();
            int indent=(lines[i].Length-row.Length)/4;
            double y=Scene+316+(i-line)*43;
            double start=132+Math.Max(0,indent-1)*48;
            if(y>H-65 || y<Scene+83)continue;
            for(int j=0;j<row.Length;j++){
                char c=row[j];
                if(c<'!'||c>'~')continue;
                int id=i*113+j;
                double s=Hash(id),a=Hash(377+id*25);
                double x=start+17.05*j;
                double age=clock-Release(x,y);
                if(age<0)continue;
                double u=Sat(age/(1.18+.61*s));
                double bend=Ease(.04,.98,u);
                double pulse=S(Pi*u);
                double wave=Tau*(.97*u+a*.34)+x*.0016;
                double px=L(x,leafX,bend)+pulse*(256*C(wave)+253*(s-.5));
                double py=L(y,leafY+85,bend)+pulse*(86*S(wave*1.5)+180*(a-.5));
                double gain=Ease(0,.125,age)*Ease(.99,.78,u);
                if(gain<.02)continue;
                int ink=Mix(0xff1d62,0xff94b3,a);
                if(id%8==0)ink=0x5cbab8;
                double scale=L(2.1,.95+.44*s,Ease(0,.64,u));
                Stamp(c,px,py,scale,4.2*(2*a-1)*u,ink,gain*(.95+1.27*s));
                if(id%2==0){
                    double d=pulse*(22+127*a);
                    Stamp('.',px+d*C(wave),py+d*S(wave),1.43,0,ink,gain*.89);
                }
            }
        }
    }

    // Fade the panel first, then release the brighter text pixels into the wind.
    void Dissolve(Bitmap pane){
        var area=new Rectangle(0,0,W,H-Scene);
        var data=pane.LockBits(area,ImageLockMode.ReadOnly,PixelFormat.Format32bppRgb);
        Marshal.Copy(data.Scan0,shape,0,W*(H-Scene));
        pane.UnlockBits(data);
        double chrome=Ease(12.64,11.8,clock);
        for(int j=0;j<H-Scene;j++){
            bool code=j>78 && j<554;
            for(int x=0,i=j*W;x<W;x++,i++){
                int color=shape[i]&0xffffff;
                int k=Scene*W+i;
                double visibility=chrome;
                if(code && x>110 && x<1051){
                    double light=Math.Max(color>>16,Math.Max(color>>8&255,color&255));
                    double opacity=Ease(43,120,light)*Ease(78,110,j)*Ease(554,522,j);
                    double wind=Ease(.14,0,clock-Release(x,j+Scene));
                    visibility=Math.Max(chrome,opacity*wind);
                }
                pixels[k]=Mix(pixels[k],color,visibility);
            }
        }
        var target=output.LockBits(new Rectangle(0,Scene,W,H-Scene),ImageLockMode.WriteOnly,PixelFormat.Format32bppRgb);
        Marshal.Copy(pixels,Scene*W,target.Scan0,W*(H-Scene));
        output.UnlockBits(target);
    }
    void FadeShore(){
        if(clock>17.4)return;
        for(int y=Scene-115;y<Scene;y++){
            double fade=L(Ease(Scene,Scene-115,y),1,Ease(11.79,12.65,clock));
            for(int k=y*W;k<(y+1)*W;k++)pixels[k]=Mul(pixels[k],fade);
        }
    }

    struct PointOfLight{
        public double x,y,weight,seed;
        public int group;
    }
    readonly List<PointOfLight> lettering=new List<PointOfLight>();
    void PrepareLetters(){
        // Leave the second letter open for the moon.
        Letter("L",190,MoonY,175,202,0);
        Letter("V",648,MoonY,208,202,0);
        Letter("E",875,MoonY,174,202,0);
        Letter("M",414,1092,244,202,1);
        Letter("E",687,1092,174,202,1);
    }
    // Sample a font outline in 4 by 5 pixel cells. Coverage controls the brightness
    // of the ASCII character that will occupy each cell.
    void Letter(string ch,double x,double y,float width,float height,int group){
        using(var mask=new Bitmap(300,240))
        using(var g=Graphics.FromImage(mask))
        using(var path=new System.Drawing.Drawing2D.GraphicsPath())
        using(var font=new FontFamily("Times New Roman")){
            path.AddString(ch,font,0,270,new PointF(0,0),StringFormat.GenericTypographic);
            var b=path.GetBounds();
            g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TranslateTransform(150-width/2,120-height/2);
            g.ScaleTransform(width/b.Width,height/b.Height);
            g.TranslateTransform(-b.Left,-b.Top);
            g.FillPath(Brushes.White,path);
            for(int v=0;v<240;v+=5)for(int u=0;u<300;u+=4){
                double a=0;
                for(int j=0;j<5;j++)for(int i=0;i<4;i++)
                    a+=mask.GetPixel(u+i,v+j).R/5100.0;
                if(a<.05)continue;
                int k=lettering.Count;
                lettering.Add(new PointOfLight{
                    x=x+u-148,y=y+v-117.5,seed=Hash(k+81),
                    weight=Math.Sqrt(a),group=group});
            }
        }
    }

    void Finale(){
        double clear=Ease(16.12,17.40,clock);
        if(clear<=0)return;
        if(clock<17.4){
            for(int i=0;i<H*W;i++)pixels[i]=Mul(pixels[i],1-clear);
        }
        bounds=H;
        double cx=clock<17.4?WaterX(303):MoonX;
        double cy=clock<17.4?WaterY(shore-162):MoonY;
        double radius=clock<17.4?120*zoom:MoonR;
        double aspect=clock<17.4?tilt:1;
        // Keep pushing in as the last ripples settle.
        double zoomIn=1+.054*Ease(17.8,20.6,clock);
        cx=540+(cx-540)*zoomIn;
        cy=960+(cy-960)*zoomIn;
        double love=Ease(LoveAt-.04,LoveAt+.13,clock);
        double pulse=Ease(17.92,18.04,clock)*Ease(18.53,18.04,clock);
        radius*=zoomIn*(1+.036*pulse);
        for(int j=-39;j<=39;j++)for(int i=-45;i<=45;i++){
            double u=i*5.0/radius,v=j*6.0/radius;
            double r=Math.Sqrt(u*u+v*v);
            if(r>1.012)continue;
            int id=(39+j)*92+i+46;
            double seed=Hash(id+412);
            double phase=clock-16;
            double rock=.5+.17*S(6*u+S(v*7))+.17*C(7*v+S(u*12));
            rock+=.13*S(u*17+v*11)+.1*C(v*28+u*9);
            double shade=Ease(.83,.99,r);
            double ring=Ease(.49,.95,r);
            double l=(.34+.41*seed+.59*rock+.58*shade)*(1+.06*S(phase*3+id));
            l*=L(1,.49+.54*ring,love);
            double jitter=(1-clear)*6*S(phase*3+v*46);
            int tint=Mix(0x4486a5,0xf1fffa,.06+.88*rock+.54*shade);
            Stamp(Code(id+829),cx+i*5+jitter,cy+j*6*aspect,.94,0,
                  tint,l*clear*Ease(1.012,.97,r));
        }
        for(int i=0;i<420;i++){
            double angle=Tau*i/420;
            Spark(cx+radius*C(angle),cy+radius*aspect*S(angle),0xc7ffff,clear*1.4);
        }
        if(clock>=LoveAt-.17)Words(zoomIn);
        bounds=Scene;
    }
    void Words(double zoomIn){
        int k=0;
        foreach(PointOfLight p in lettering){
            int id=++k;
            double age=clock-(p.group==0?LoveAt:MeAt);
            if(age<-.17)continue;
            double open=Ease(-.145+.073*p.seed,-.018+.137*p.seed,age);
            double appear=Ease(-.16+.091*p.seed,-.04+.073*p.seed,age);
            double swirl=Sq(1-open);
            double x=540+(p.x-540)*zoomIn+89*swirl*S(id*8);
            double y=960+(p.y-960)*zoomIn+114*swirl*C(id*5);
            int ink=p.group==0?Mix(0xa1d7e2,0xfffcf1,p.seed):
                                  Mix(0xfe386b,0xff9a9d,p.seed);
            double strength=(.51+.36*p.seed)*p.weight;
            double gain=appear*strength*(.36+.64*open);
            char c="a6o#0mek8Gbtx*@"[id%15];
            Stamp(c,x,y,.785,swirl*id*.05,ink,gain*(1+.07*S(id+clock*3)));
        }
    }
}
