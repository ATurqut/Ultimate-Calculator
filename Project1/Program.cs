using System;
using System.IO;
using System.Net;
using System.Threading;

namespace UltimateCalculatorOS
{
    class Program
    {
        static string faylAdi = "hesablama_tarixcesi.txt";
        static ConsoleColor temaRengi = ConsoleColor.Green;

        // AI VƏ HESABLAMA YADDAŞ HÜCEYRƏLƏRİ
        static string istifadeciAdi = "";
        static string sonDanisilanMovzu = "";
        static double kalkulyatorYaddasi = 0;

        static void Main(string[] args)
        {
            Console.Title = "🧮 ULTIMATE CALCULATOR ENGINE v11.0 🧮";
            CyberIntro(); // Sənin istədiyin o xüsusi Calculator giriş ekranı!

            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = temaRengi;
                Console.WriteLine("  ╔═══════════════════════════════════════════════════╗");
                Console.WriteLine("  ║          ULTIMATE CALCULATOR ENGINE v11.0         ║");
                Console.WriteLine("  ╚═══════════════════════════════════════════════════╝");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("   [1] Standart Riyazi Hesablamalar (+, -, *, /)");
                Console.WriteLine("   [2] Qabaqcıl Riyaziyyat (√ Kök, % Faiz, |x| Modul)");
                Console.WriteLine("   [3] Canlı Kripto Kursları (BTC / ETH LIVE DATA)");
                Console.WriteLine("   [4] Sürətli Valyuta Çevirici (USD -> AZN)");
                Console.WriteLine("   [5] Temperatur Çevirici (Celsius -> Fahrenheit)");
                Console.WriteLine("   [6] Jarvis AI Chatbot (Ağıllı Köməkçi Rejimi 🧠)");
                Console.WriteLine("   [7] Sistem və Avadanlıq (Hardware Monitor)");
                Console.WriteLine("   [8] Matrix Rəqəm Yağışı (Digital Rain Screensaver)");
                Console.WriteLine("   [9] Kalkulyator Yaddaşına Bax / Sıfırla (MR/MC)");
                Console.WriteLine("   [10] Terminal Temasını və Rəngini Dəyiş");
                Console.WriteLine("   [11] Hesablama Loglarını İdarə Et (Bax/Sil)");
                Console.WriteLine("   [12] Kalkulyatordan Çıxış");
                Console.ResetColor();
                Console.WriteLine("  -----------------------------------------------------");

                Console.Write("  ⚡ [CALC-COMMAND] -> Seçim edin (1-12): ");
                string secim = Console.ReadLine() ?? "";

                if (secim == "1") HesablamaApar();
                else if (secim == "2") QabaqcilRiyaziyyat();
                else if (secim == "3") CanliKurslariGoster();
                else if (secim == "4") ValyutaCevirici();
                else if (secim == "5") TemperaturCevirici();
                else if (secim == "6") JarvisChatbot();
                else if (secim == "7") SistemMelumatlariniGoster();
                else if (secim == "8") MatrixRain();
                else if (secim == "9") YaddasiIdareEt();
                else if (secim == "10") TemaniDegis();
                else if (secim == "11") LogIdareEt();
                else if (secim == "12")
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n\n   ⚠️ CALCULATOR OFFLINE. SYSTEM SHUTDOWN... 🕶️\n\n");
                    Console.ResetColor();
                    break;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("  ❌ Səhv komanda!");
                    Console.Beep(300, 400);
                    Thread.Sleep(800);
                }
            }
        }

        // 🧮 SƏNİN İSTƏDİYİN "CALCULATOR" GİRİŞ EKRANI
        static void CyberIntro()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            string introText = "Initializing Calculator Systems...\nLoading Math Matrix Engine...\nConnecting Network Protocols...\nCalculator Ready for Computations.";
            foreach (char c in introText) { Console.Write(c); Thread.Sleep(15); }
            Console.Beep(1200, 250);
            Thread.Sleep(600);
        }

        // [1] STANDART HESABLAMA
        static void HesablamaApar()
        {
            Console.Clear();
            Console.WriteLine("  --- STANDART HESABLAMA ---");
            double eded1 = EdedAl("  📥 [ƏDƏD 1] -> ");
            Console.Write("  ⚡ [ƏMƏLİYYAT] -> (+, -, *, /): ");
            string emeliyyat = Console.ReadLine() ?? "";
            double eded2 = EdedAl("  📥 [ƏDƏD 2] -> ");

            double netice = 0;
            if (emeliyyat == "+") netice = eded1 + eded2;
            else if (emeliyyat == "-") netice = eded1 - eded2;
            else if (emeliyyat == "*") netice = eded1 * eded2;
            else if (emeliyyat == "/") netice = eded2 != 0 ? eded1 / eded2 : 0;

            MenziliGoster($"{eded1} {emeliyyat} {eded2} = {netice}", netice);
        }

        // [2] QABAQCIL RİYAZİYYAT
        static void QabaqcilRiyaziyyat()
        {
            Console.Clear();
            Console.WriteLine("  --- QABAQCIL RİYAZİYYAT ---");
            Console.WriteLine("  [1] Kvadrat Kök (√) | [2] Faiz (%) | [3] Modul (|x|)");
            Console.Write("  Seçiminiz: ");
            string secim = Console.ReadLine() ?? "";

            if (secim == "1")
            {
                double eded = EdedAl("  📥 Ədəd: ");
                if (eded >= 0) { double netice = Math.Sqrt(eded); MenziliGoster($"√{eded} = {netice}", netice); }
                else { Console.WriteLine("  ❌ Mənfi ədədin kökü olmur!"); Console.ReadKey(); }
            }
            else if (secim == "2")
            {
                double eded = EdedAl("  📥 Ədəd: ");
                double faiz = EdedAl("  📥 Faiz %: ");
                double netice = (eded * faiz) / 100;
                MenziliGoster($"{eded} ədədinin {faiz}%-i = {netice}", netice);
            }
            else if (secim == "3")
            {
                double eded = EdedAl("  📥 Ədəd: ");
                double netice = Math.Abs(eded);
                MenziliGoster($"|{eded}| = {netice}", netice);
            }
        }

        // [3] CANLI KRİPTO DATA
        static void CanliKurslariGoster()
        {
            Console.Clear(); Console.Write("  🔄 Canlı məlumatlar çəkilir... ");
            try
            {
                using (WebClient client = new WebClient())
                {
                    string btcData = client.DownloadString("https://api.coinbase.com/v2/prices/BTC-USD/spot");
                    string btcPrice = btcData.Split("\"amount\":\"")[1].Split("\"")[0];
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\n  💰 Bitcoin (BTC) : ${Convert.ToDouble(btcPrice):N2} USD");
                }
            }
            catch { Console.WriteLine("\n  ❌ İnternet xətası!"); }
            Console.ResetColor(); Console.ReadKey();
        }

        // [4] VALYUTA ÇEVİRİCİ
        static void ValyutaCevirici()
        {
            Console.Clear();
            double usd = EdedAl("  📥 Dollar (USD) məbləği: ");
            double mezenne = 1.70;
            double aznNetice = usd * mezenne;
            MenziliGoster($"{usd} USD = {aznNetice:N2} AZN", aznNetice);
        }

        // [5] TEMPERATUR ÇEVİRİCİ
        static void TemperaturCevirici()
        {
            Console.Clear();
            double celsius = EdedAl("  📥 Selsi (°C) dərəcəsi: ");
            double fahrenheit = (celsius * 9 / 5) + 32;
            MenziliGoster($"{celsius}°C = {fahrenheit}°F", fahrenheit);
        }

        // [6] JARVIS AI CHATBOT (AZƏRBAYCAN DİLİNDƏ)
        static void JarvisChatbot()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  ╔═══════════════════════════════════════════════════╗");
            Console.WriteLine("  ║               JARVIS SÜNİ İNTELLEKT               ║");
            Console.WriteLine("  ╚═══════════════════════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("   🤖 Jarvis: Danışmağa hazıram, qaqaş! (Çıxmaq üçün 'çıx' yazın)\n");
            Console.ResetColor();

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("  👤 Sən: ");
                string sual = (Console.ReadLine() ?? "").ToLower().Trim();

                if (sual == "exit" || sual == "çıx") break;
                if (string.IsNullOrEmpty(sual)) continue;

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("  🤖 Jarvis: ");

                if (sual.Contains("mənim adım") || sual.Contains("menim adim"))
                {
                    string[] hisseler = sual.Split(new string[] { "adım", "adim" }, StringSplitOptions.None);
                    if (hisseler.Length > 1)
                    {
                        istifadeciAdi = hisseler[1].Replace("dır", "").Replace("dir", "").Trim();
                        Console.WriteLine($"Tanış olduq, {Char.ToUpper(istifadeciAdi[0]) + istifadeciAdi.Substring(1)}! Yaddaşımdasan.");
                    }
                    sonDanisilanMovzu = "tanışlıq";
                }
                else if (sual.Contains("adım nə") || sual.Contains("adim ne"))
                {
                    if (!string.IsNullOrEmpty(istifadeciAdi)) Console.WriteLine($"Sənin adın {Char.ToUpper(istifadeciAdi[0]) + istifadeciAdi.Substring(1)}-dır.");
                    else Console.WriteLine("Adını hələ mənə deməmisən axı.");
                }
                else if (sual.Contains("salam")) Console.WriteLine("Salam! Sənə necə kömək edə bilərəm?");
                else if (sual.Contains("necəsən")) Console.WriteLine("Əlayam! Hesablamalar arasında qaçıram. Sən necəsən?");
                else if (sual.Contains("kod") || sual.Contains("kalkulyator")) Console.WriteLine("Bu proqramı birlikdə mükəmməl səviyyəyə gətirdik!");
                else Console.WriteLine("Sualını tam anlaya bilmədim, amma özümü inkişaf etdirirəm!");

                Console.ResetColor(); Console.WriteLine();
            }
        }

        // [7] HARDWARE MONITOR
        static void SistemMelumatlariniGoster()
        {
            Console.Clear(); Console.ForegroundColor = temaRengi;
            Console.WriteLine($"  👤 İstifadəçi: {Environment.UserName} | 💻 OS: {Environment.OSVersion}");
            Console.WriteLine($"  ⚙️ Nüvə Sayı: {Environment.ProcessorCount} | ⏱️ Aktivlik: {(Environment.TickCount64 / 1000) / 60} dəq.");
            Console.ReadKey();
        }

        // [8] MATRIX DIGITAL RAIN
        static void MatrixRain()
        {
            Console.Clear(); Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("  Matrix Rain Aktivdir... Çıxmaq üçün [ESC] sıxın!"); Thread.Sleep(1000); Console.Clear();
            Random rand = new Random(); int width = Console.WindowWidth; int[] y = new int[width];
            for (int x = 0; x < width; x++) y[x] = rand.Next(Console.WindowHeight);
            while (true)
            {
                if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Escape) break;
                for (int x = 0; x < width; x++)
                {
                    Console.SetCursorPosition(x, y[x]); Console.Write((char)rand.Next(33, 126));
                    y[x]++; if (y[x] >= Console.WindowHeight || rand.Next(100) > 95) y[x] = 0;
                }
                Thread.Sleep(30);
            }
        }

        // [9] KALKULYATOR YADDAŞI
        static void YaddasiIdareEt()
        {
            Console.Clear();
            Console.WriteLine($"  📌 Hazırda M+ yaddaşında olan rəqəm: {kalkulyatorYaddasi}");
            Console.WriteLine("  [1] Yaddaşı Sıfırla (MC) | [2] Geri Qayıt");
            if (Console.ReadLine() == "1") { kalkulyatorYaddasi = 0; Console.WriteLine("  ✅ Sıfırlandı."); Thread.Sleep(600); }
        }

        // [10] TEMA DƏYİŞDİRMƏ
        static void TemaniDegis()
        {
            Console.Clear(); Console.WriteLine("  [1] Yaşıl | [2] Bənövşəyi | [3] Mavi"); string t = Console.ReadLine() ?? "";
            if (t == "1") temaRengi = ConsoleColor.Green; else if (t == "2") temaRengi = ConsoleColor.Magenta; else if (t == "3") temaRengi = ConsoleColor.Cyan;
        }

        // [11] LOG İDARƏETMƏSİ
        static void LogIdareEt()
        {
            Console.Clear(); Console.WriteLine("  [1] Loglara Bax | [2] Logları Sil"); string s = Console.ReadLine() ?? "";
            if (s == "1" && File.Exists(faylAdi)) foreach (var line in File.ReadAllLines(faylAdi)) Console.WriteLine($"   📟 {line}");
            else if (s == "2") { File.Delete(faylAdi); Console.WriteLine("  ✅ Silindi."); }
            Console.ReadKey();
        }

        // ORTAQ METODLAR
        static void MenziliGoster(string mesaj, double sonNetice)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n  ╠═══ NƏTİCƏ: {mesaj}"); Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("  💾 Bu nəticə M+ yaddaşına yazılsın? (b/x): ");
            if (Console.ReadLine()?.ToLower() == "b") { kalkulyatorYaddasi = sonNetice; Console.WriteLine("  ✅ Yaddaşa yazıldı!"); }
            File.AppendAllText(faylAdi, $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] {mesaj}" + Environment.NewLine);
            Console.ResetColor(); Console.ReadKey();
        }

        static double EdedAl(string mesaj)
        {
            double eded; Console.Write(mesaj);
            while (!double.TryParse(Console.ReadLine(), out eded)) { Console.WriteLine("  ❌ Səhv rəqəm!"); Console.Write(mesaj); }
            return eded;
        }
    }
}