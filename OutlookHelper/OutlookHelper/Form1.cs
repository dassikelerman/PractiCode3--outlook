using System;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;
using Outlook = Microsoft.Office.Interop.Outlook;

namespace OutlookHelper
{
    public partial class Form1 : Form
    {
        FileSystemWatcher watcher;

        private readonly object lockObj = new object();
        private string lastHandledFile = null;
        private DateTime lastHandledTime = DateTime.MinValue;

        public Form1()
        {
            InitializeComponent();
            StartWatcher();
        }

        private void StartWatcher()
        {
            string folder = @"C:\OutlookHelper";
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            watcher = new FileSystemWatcher(folder);
            watcher.Filter = "mail.json";
            watcher.NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size;
            watcher.Changed += Watcher_Changed;
            watcher.EnableRaisingEvents = true;

            MessageBox.Show("Watching folder: " + folder);
        }

        private void Watcher_Changed(object sender, FileSystemEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => Watcher_Changed(sender, e)));
                return;
            }

            lock (lockObj)
            {
                // מניעת כפילות: אם הקובץ זהה והאירוע קרה לפני פחות מ-2 שניות, נתעלם
                if (lastHandledFile == e.FullPath && (DateTime.Now - lastHandledTime).TotalSeconds < 2)
                    return;

                lastHandledFile = e.FullPath;
                lastHandledTime = DateTime.Now;
            }

            // המתנה עד שהקובץ פנוי לקריאה
            for (int i = 0; i < 10; i++) // עד 10 ניסיונות
            {
                try
                {
                    using (FileStream stream = File.Open(e.FullPath, FileMode.Open, FileAccess.Read, FileShare.None))
                    {
                        break; // הקובץ פנוי, יוצאים מהלולאה
                    }
                }
                catch
                {
                    System.Threading.Thread.Sleep(100); // המתן 100ms והמשך לנסות
                }
            }

            try
            {
                if (!File.Exists(e.FullPath))
                {
                    MessageBox.Show("קובץ mail.json לא נמצא!");
                    return;
                }

                var json = File.ReadAllText(e.FullPath);
                var mails = JsonSerializer.Deserialize<MailData[]>(json);

                if (mails == null || mails.Length == 0)
                {
                    MessageBox.Show("שגיאה: תוכן הקובץ ריק או לא תקין!");
                    return;
                }

                var outlook = new Outlook.Application();
                var ns = outlook.GetNamespace("MAPI");

                // מציאת חשבון תקין
                Outlook.Account chosenAccount = null;
                foreach (Outlook.Account acc in ns.Accounts)
                {
                    if (!string.IsNullOrEmpty(acc.SmtpAddress))
                    {
                        chosenAccount = acc;
                        break;
                    }
                }

                Outlook.MailItem firstDraft = null;

                foreach (var mail in mails)
                {
                    var draft = (Outlook.MailItem)outlook.CreateItem(Outlook.OlItemType.olMailItem);
                    draft.Subject = mail.Subject;
                    draft.To = mail.To;
                    draft.Body = mail.Body;

                    if (chosenAccount != null)
                        draft.SendUsingAccount = chosenAccount;

                    if (!string.IsNullOrEmpty(mail.AttachmentPath) && File.Exists(mail.AttachmentPath))
                        draft.Attachments.Add(mail.AttachmentPath);

                    draft.Save();

                    if (firstDraft == null)
                        firstDraft = draft;
                }

                // פותחים חלון Outlook רק עבור הטיוטה הראשונה
                if (firstDraft != null)
                    firstDraft.Display();
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה ביצירת טיוטות: " + ex.Message);
            }
        }
    }

    public class MailData
    {
        public string Subject { get; set; }
        public string To { get; set; }
        public string Body { get; set; }
        public string AttachmentPath { get; set; }
    }
}
