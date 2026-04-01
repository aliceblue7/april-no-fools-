namespace MyListView
{
    public partial class MainForm : System.Windows.Forms.Form
    {
        public MainForm()
        {
            InitializeComponent();
            txtFolderPath.Text = "C:\\";
            //налаштування списку іконок для Listview
            lvExplorer.LargeImageList = new ImageList();
            lvExplorer.LargeImageList.ImageSize = new Size(90, 65);
            lvExplorer.MultiSelect = false;//не можна виділяти кілька елементи
            //lvExplorer.ListViewItemSorter = new ListViewIndexComparer();
            lvExplorer.InsertionMark.Color = Color.Green;
            lvExplorer.AllowDrop = true;//можна перетягувати елементи
        }

        private void LoadingData()
        {
            string path = txtFolderPath.Text;
            //Як отримати список папок в папці
            string[] folders = Directory.GetDirectories(path);
            string strMessage = "";
            foreach (var folder in folders)
            {
                strMessage += folder + "\n";
                string key = Guid.NewGuid().ToString();
                ListViewItem item = new ListViewItem();
                item.Tag = folder;
                item.Text = Path.GetFileName(folder);//відображається лише назва папки
                item.ImageKey = key;
                //lvExplorer.LargeImageList.Images.Add(key, Image.FromFile(dlg.FileName));
                lvExplorer.Items.Add(item);//+папка в візуальному списку

            }
            //MessageBox.Show(strMessage, "Список папок");
            txtViewInfo.Text = strMessage;//відображення інформації про папки в текстовому полі
            //Як отримати список файлів в папці
            string[] files = Directory.GetFiles(path);
            strMessage = "";
            foreach (var file in files)
            {
                strMessage += file + "\n";
            }
            txtViewInfo.Text += strMessage;//відображення інформації про файли в текстовому полі
            //MessageBox.Show(strMessage, "Список файлів");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadingData();//запуск функції
        }
    }
}
