using DesktopApp.DTO;
using DesktopApp.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json.Serialization;

namespace DesktopApp.Services
{
    public static class ApiKliens
    {
        private static string cim = ConfigurationManager.AppSettings["ApiUrl"] + '/';

        private static HttpClient http = new HttpClient
        {
            BaseAddress = new Uri(cim),
            Timeout = TimeSpan.FromSeconds(15)
        };

        private static JsonSerializerSettings kuldesBeallitas = new JsonSerializerSettings
        {
            ContractResolver = new CamelCasePropertyNamesContractResolver()
        };
        private static async Task<string> Get(string utvonal)
        {
            HttpResponseMessage valasz;
            try
            {
                valasz = await http.GetAsync(utvonal);
            }
            catch (Exception)
            {
                throw new Exception("Nem sikerült elérni a szervert. Ellenőrizd az internet kapcsolatot.");
            }
            return await ValaszFeldolgozasa(valasz);
        }

        private static async Task<string> Post(string utvonal, object adat)
        {
            string json = JsonConvert.SerializeObject(adat, kuldesBeallitas);
            StringContent tartalom = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage valasz;

            try
            {
                valasz = await http.PostAsync(utvonal, tartalom);
            } catch (Exception) 
            {
                throw new Exception("Nem sikerült elérni a szervert. Ellenőrizd az internet kapcsolatot.");
            }
            return await ValaszFeldolgozasa(valasz);
        }
        private static async Task<string> Put(string utvonal, object adat)
        {
            string json = JsonConvert.SerializeObject(adat, kuldesBeallitas);
            StringContent tartalom = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage valasz;

            try
            {
                valasz = await http.PutAsync(utvonal, tartalom);
            }
            catch (Exception)
            {
                throw new Exception("Nem sikerült elérni a szervert. Ellenőrizd az internet kapcsolatot.");
            }
            return await ValaszFeldolgozasa(valasz);
        }
        private static async Task<string> Delete(string utvonal)
        {
            HttpResponseMessage valasz;
            try
            {
                valasz = await http.DeleteAsync(utvonal);
            }
            catch (Exception)
            {
                throw new Exception("Nem sikerült elérni a szervert. Ellenőrizd az internet kapcsolatot.");
            }
            return await ValaszFeldolgozasa(valasz);
        }
        private static async Task<string> ValaszFeldolgozasa(HttpResponseMessage valasz)
        {
            string szoveg = await valasz.Content.ReadAsStringAsync();

            if (valasz.StatusCode == HttpStatusCode.Unauthorized && Munkamenet.Token != null)
            {
                Munkamenet.Kilepes();
                MessageBox.Show("A munkamenet lejárt. Jelentkezz be újra.", "Kijelentkezés",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                foreach (Form ablak in Application.OpenForms)
                {
                    if (ablak is MainForm)
                    {
                        ablak.Close();
                        break;
                    }
                }
                throw new Exception("A munkamenet lejárt.");
            }

            if (valasz.IsSuccessStatusCode)
            {
                return szoveg;
            }
            string uzenet = "Ismeretlen hiba történt. (" + (int)valasz.StatusCode + ")\n" + (szoveg.Length > 500 ? szoveg.Substring(0, 500) : szoveg);
            try
            {
                SzerverValasz hiba = JsonConvert.DeserializeObject<SzerverValasz>(szoveg);
                if (hiba != null && hiba.Error != null)
                {
                    uzenet = hiba.Error;
                }
            }
            catch (Exception)
            {
            }
            throw new Exception(uzenet);
        }

        public static async Task<List<Intezmeny>> IntezmenyekLekerese()
        {
            string json = await Get("institutions");
            return JsonConvert.DeserializeObject<List<Intezmeny>>(json);
        }

        public static async Task<string> IskolaRegisztracio(object adatok)
        {
            string json = await Post("registrations", adatok);
            SzerverValasz valasz = JsonConvert.DeserializeObject<SzerverValasz>(json);
            return valasz.Message;
        }
        public static async Task<string> IskolaAktivalas(object adatok)
        {
            string json = await Post("registrations/activate", adatok);
            SzerverValasz valasz = JsonConvert.DeserializeObject<SzerverValasz>(json);
            return valasz.Message;
        }

        public static void TokenBeallitasa(string token)
        {
            if (token == null)
            {
                http.DefaultRequestHeaders.Authorization = null;
            }
            else
            {
                http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public static async Task<BelepesValasz> Bejelentkezes(object adatok)
        {
            string json = await Post("auth/login", adatok);
            return JsonConvert.DeserializeObject<BelepesValasz>(json);
        }

        public static async Task<string> KodKeresJelszohoz(object adatok)
        {
            string json = await Post("auth/forgot-password", adatok);
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }

        public static async Task<string> JelszoVisszaallitas(object adatok)
        {
            string json = await Post("auth/reset-password", adatok);
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }
        public static async Task<List<Osztaly>> OsztalyokLekerese()
        {
            string json = await Get("classes");
            return JsonConvert.DeserializeObject<List<Osztaly>>(json);
        }
        public static async Task<List<Diak>> DiakokLekerese()
        {
            string json = await Get("students");
            return JsonConvert.DeserializeObject<List<Diak>>(json);
        }
        public static async Task<string> DiakFelvetele(object adatok)
        {
            string json = await Post("students", adatok);
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }
        public static async Task<string> DiakModositasa(int id, object adatok)
        {
            string json = await Put("students/" + id, adatok);
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }
        public static async Task<List<Tanar>> TanarokLekerese()
        {
            string json = await Get("teachers");
            return JsonConvert.DeserializeObject<List<Tanar>>(json);
        }
        public static async Task<string> OsztalyFelvetele(object adatok)
        {
            string json = await Post("classes", adatok);
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }
        public static async Task<string> OsztalyModositasa(int id, object adatok)
        {
            string json = await Put("classes/" + id, adatok);
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }
        public static async Task<string> DiakStatuszModositasa(int id, string statusz)
        {
            string json = await Put("students/" + id + "/archive", new { statusz = statusz });
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }

        public static async Task<string> FiokModositasa(int id, bool aktiv)
        {
            string json = await Put("students/" + id + "/account", new { aktiv = aktiv });
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }

        public static async Task<string> UjJelszo(int id)
        {
            string json = await Post("students/" + id + "/password", new { });
            return JObject.Parse(json)["jelszo"].ToString();
        }
        public static async Task<List<CsvSor>> ImportEllenorzes(List<CsvSor> sorok)
        {
            string json = await Post("students/import", new { sorok = sorok, mentes = false });
            return JsonConvert.DeserializeObject<List<CsvSor>>(json);
        }
        public static async Task<string> Importalas(List<CsvSor> sorok)
        {
            string json = await Post("students/import", new { sorok = sorok, mentes = true });
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }
        public static async Task<string> DiakTorlese(int id)
        {
            string json = await Delete("students/" + id);
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }
        public static async Task<List<MeghivoSor>> MeghivokGeneralasa(int osztalyId)
        {
            string json = await Post("students/invitations", new { osztalyId = osztalyId });
            return JsonConvert.DeserializeObject<List<MeghivoSor>>(json);
        }
        public static async Task<string> AktivTanev()
        {
            string json = await Get("school-years/active");
            return JObject.Parse(json)["cim"].ToString();
        }
        public static async Task TanevValtas(List<OsztalyLeptetes> osztalyok, List<string> uj9, bool ofok)
        {
            await Post("school-years/rollover", new { osztalyok = osztalyok, uj9 = uj9, ofok = ofok });
        }
        public static async Task<List<Kerelem>> KerelmekLekerese()
        {
            string json = await Get("requests");
            return JsonConvert.DeserializeObject<List<Kerelem>>(json);
        }
        public static async Task KerelemFelvetele(object adat)
        {
            await Post("requests", adat);
        }
        public static async Task<string> KerelemMegnyitasa(int id)
        {
            string json = await Post("requests/" + id + "/open", new { });
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }
        public static async Task<List<Kotelezettseg>> KotelezettsegekLekerese(int kerelemId)
        {
            string json = await Get("requests/" + kerelemId + "/obligations");
            return JsonConvert.DeserializeObject<List<Kotelezettseg>>(json);
        }
        public static async Task<string> KerelemModositasa(int id, object adat)
        {
            string json = await Put("requests/" + id, adat);
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }

        public static async Task<string> KerelemLezarasa(int id)
        {
            string json = await Post("requests/" + id + "/close", new { });
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }

        public static async Task<string> KerelemVisszavonasa(int id)
        {
            string json = await Post("requests/" + id + "/cancel", new { });
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }
        public static async Task<string> KerelemUjranyitasa(int id)
        {
            string json = await Post("requests/" + id + "/reopen", new { });
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }
        public static async Task<string> KerelemTorlese(int id)
        {
            string json = await Delete("requests/" + id);
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }
        public static async Task<string> KedvezmenyMentese(int id, object adat)
        {
            string json = await Put("obligations/" + id + "/discount", adat);
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }
        public static async Task<string> VisszafizetesRogzitese(int id)
        {
            string json = await Post("obligations/" + id + "/refund", new { });
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }

        public static async Task<string> Visszavetel(int kotelezettsegId, bool elveszett)
        {
            string json = await Post("obligations/" + kotelezettsegId + "/return", new { elveszett = elveszett });
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }

        public static async Task<List<Termek>> TermekekLekerese()
        {
            string json = await Get("products");
            return JsonConvert.DeserializeObject<List<Termek>>(json);
        }

        public static async Task<string> TermekFelvetele(object adat)
        {
            string json = await Post("products", adat);
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }

        public static async Task<string> TermekModositasa(int id, object adat)
        {
            string json = await Put("products/" + id, adat);
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }

        public static async Task<string> TermekAktivalasa(int id, bool aktiv)
        {
            string json = await Put("products/" + id + "/active", new { aktiv = aktiv });
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }

        public static async Task<List<KerelemTetel>> KerelemTetelei(int kerelemId)
        {
            string json = await Get("requests/" + kerelemId + "/items");
            return JsonConvert.DeserializeObject<List<KerelemTetel>>(json);
        }

        public static async Task<List<RendelesSor>> RendelesLekerese(int kerelemId, int kotelezettsegId)
        {
            string json = await Get("requests/" + kerelemId + "/orders/" + kotelezettsegId);
            return JsonConvert.DeserializeObject<List<RendelesSor>>(json);
        }

        public static async Task<string> RendelesMentese(int kerelemId, int kotelezettsegId, List<RendelesSor> sorok)
        {
            string json = await Put("requests/" + kerelemId + "/orders/" + kotelezettsegId, new { sorok = sorok });
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }

        public static async Task<List<RendelesOsszesito>> RendelesOsszesitoLekerese(int kerelemId)
        {
            string json = await Get("requests/" + kerelemId + "/order-summary");
            return JsonConvert.DeserializeObject<List<RendelesOsszesito>>(json);
        }

        public static async Task<List<TargyHaladas>> TargyHaladasLekerese(int kerelemId)
        {
            string json = await Get("requests/" + kerelemId + "/item-progress");
            return JsonConvert.DeserializeObject<List<TargyHaladas>>(json);
        }

        public static async Task<string> TargyakBeerkeztek(int kerelemId)
        {
            string json = await Post("requests/" + kerelemId + "/items-received", new { });
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }

        public static async Task<string> AtadasOfonek(int kerelemId, int osztalyId)
        {
            string json = await Post("requests/" + kerelemId + "/classes/" + osztalyId + "/handover", new { });
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }
        public static async Task<List<NyitottTetel>> NyitottTetelekLekerese(int diakId)
        {
            string json = await Get("cashdesk/students/" + diakId + "/open-items");
            return JsonConvert.DeserializeObject<List<NyitottTetel>>(json);
        }
        public static async Task<RogzitettBizonylat> BefizetesRogzitese(object adatok)
        {
            string json = await Post("cashdesk/receipts", adatok);
            return JsonConvert.DeserializeObject<RogzitettBizonylat>(json);
        }
        public static async Task<List<Leadas>> LeadasokLekerese()
        {
            string json = await Get("cashdesk/handovers");
            return JsonConvert.DeserializeObject<List<Leadas>>(json);
        }
        public static async Task<List<LeadasTetel>> LeadasTetelei(int id)
        {
            string json = await Get("cashdesk/handovers/" + id + "/items");
            return JsonConvert.DeserializeObject<List<LeadasTetel>>(json);
        }
        public static async Task<string> LeadasAtvetele(int id, object adatok)
        {
            string json = await Post("cashdesk/handovers/" + id + "/accept", adatok);
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }
        public static async Task<string> LeadasVisszadobasa(int id, object adatok)
        {
            string json = await Post("cashdesk/handovers/" + id + "/reject", adatok);
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }
        public static async Task<Bizonylat> BizonylatLekerese(int id)
        {
            string json = await Get("cashdesk/receipts/" + id);
            return JsonConvert.DeserializeObject<Bizonylat>(json);
        }
        public static async Task<PenztarAllapot> PenztarAllapotLekerese()
        {
            string json = await Get("cashdesk/status");
            return JsonConvert.DeserializeObject<PenztarAllapot>(json);
        }
        public static async Task<NapiForgalom> NapiForgalomLekerese(string nap)
        {
            string json = await Get("cashdesk/day?nap=" + nap);
            return JsonConvert.DeserializeObject<NapiForgalom>(json);
        }
        public static async Task<string> NapLezarasa(object adatok)
        {
            string json = await Post("cashdesk/day/close", adatok);
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }
        public static async Task<List<BizonylatSor>> BizonylatokLekerese(string tol, string ig)
        {
            string json = await Get("cashdesk/receipts?tol=" + tol + "&ig=" + ig);
            return JsonConvert.DeserializeObject<List<BizonylatSor>>(json);
        }
        public static async Task<string> BizonylatSztornozasa(int id, string indoklas)
        {
            string json = await Post("cashdesk/receipts/" + id + "/cancel", new { indoklas = indoklas });
            return JsonConvert.DeserializeObject<SzerverValasz>(json).Message;
        }
        public static async Task<List<LeadasElozmeny>> LeadasElozmenyLekerese(string tol, string ig)
        {
            string json = await Get("cashdesk/handovers/history?tol=" + tol + "&ig=" + ig);
            return JsonConvert.DeserializeObject<List<LeadasElozmeny>>(json);
        }
        public static async Task<List<ZarasSor>> ZarasokLekerese(string tol, string ig)
        {
            string json = await Get("cashdesk/closings?tol=" + tol + "&ig=" + ig);
            return JsonConvert.DeserializeObject<List<ZarasSor>>(json);
        }
        public static async Task<IranyitopultAdatok> IranyitopultLekerese()
        {
            string json = await Get("dashboard");
            return JsonConvert.DeserializeObject<IranyitopultAdatok>(json);
        }
    }
}