using FFMpegCore;
using FFMpegCore.Enums;
using Grpc.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.WindowsAPICodePack.Shell;
using Microsoft.WindowsAPICodePack.Shell.PropertySystem;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Windows;
using VideoLibrary;
using Xabe.FFmpeg;
using YoutubeDLSharp;
using YoutubeDLSharp.Helpers;
using YoutubeExtractor;

namespace AudioVideoConverter
{
    public partial class Form1 : Form
    {
        private static string pathToAddFiles = string.Empty;
        private static string destination = string.Empty;
        private static string[] pathWithFiles = { };
        private static List<string> allFilesWithPath = new List<string>();
        private static int countSongsAdded = 0;
        private static bool clearAllButton = false;
        private static HashSet<string> filesNames = new HashSet<string>();

        public Form1()
        {
            InitializeComponent();
            Thread thread = new Thread(PathToDesktop);
            thread.Start();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            GetPath();

            if (pathWithFiles != null)
            {
                richTextBoxItems.Text = string.Join("\r\n", pathWithFiles);
            }

            AddFilesToHasSet();

            richTextBoxItems.Clear();
            richTextBoxItems.Text = string.Join("\r\n", filesNames);

            labelPath.Text = $"Path from: {pathToAddFiles}";
            labelItems.Text = $"Items: {filesNames.Count()}";

            clearAllButton = false;
        }
        private void PathToDesktop()
        {
            string path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            comboBoxDestination.Text = path;
        }
        private void buttonRemove_Click(object sender, EventArgs e)
        {
            string selectedFile = richTextBoxItems.SelectedText;

            if (selectedFile != "")
            {
                filesNames.Remove(selectedFile);

                richTextBoxItems.Text = string.Join("\r\n", filesNames);

                progressBarAll.Maximum = filesNames.Count();

                labelItems.Text = $"Items: {filesNames.Count()}";
            }
            else
            {
                System.Windows.MessageBox.Show("Select a song please!");
            }
        }

        private void buttonBrowse_Click(object sender, EventArgs e)
        {
            SaveDestination();
            comboBoxDestination.Text = destination;
        }
        private void SaveDestination()
        {
            FolderBrowserDialog folderBrowserDialog1 = new FolderBrowserDialog();

            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                destination = folderBrowserDialog1.SelectedPath;
            }
            else
            {
                destination = comboBoxDestination.Text;
            }
        }
        private string[] GetPath()
        {
            countSongsAdded++;
            OpenFileDialog openFileDialog1 = OpenFile();

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pathToAddFiles = Path.GetDirectoryName(openFileDialog1.FileName)!;

                pathWithFiles = openFileDialog1.FileNames;
            }
            for (int i = 0; i < pathWithFiles.Length; i++)
            {
                allFilesWithPath.Add(pathWithFiles[i]);
            }
            return pathWithFiles;
        }

        private static OpenFileDialog OpenFile()
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog()
            {
                InitialDirectory = @"C:\",
                Title = "Browse AudioVideo Files",

                CheckFileExists = true,
                CheckPathExists = true,

                DefaultExt = "All Files",
                Filter = "All Files (*.*)|*.*",
                FilterIndex = 2,
                RestoreDirectory = true,

                Multiselect = true,

                ReadOnlyChecked = true,
                ShowReadOnly = true,
            };
            return openFileDialog1;
        }

        private HashSet<string> AddFilesToHasSet()
        {
            string[] files = richTextBoxItems.Text.Split("\n");

            for (int i = 0; i < files.Length; i++)
            {
                string file = files[i];
                string[] fileName = file.Split('\\');
                filesNames.Add(fileName[fileName.Length - 1]);
            }
            return filesNames;
        }

        private void buttonStart_Click(object sender, EventArgs e)//Button Convert
        {
            string Mp3 = ".mp3";
            string Avi = ".avi";
            string Flv = ".flv";
            string Mp4 = ".mp4";
            string Mkv = ".mkv";
            string getAnotherFormat = comboBoxFormats.Text;
            string anotherFormat = string.Empty;
            try
            {
                if (clearAllButton == false)
                {
                    if (richTextBoxItems.Text != "")
                    {
                        if (comboBoxFormats.Text != "")
                        {
                            buttonStart.BackColor = Color.Red;

                            if (getAnotherFormat[0] != '.')
                            {
                                anotherFormat = '.' + getAnotherFormat;
                            }

                            progressBarAll.Minimum = 0;
                            //progressBarAll.Maximum = allFilesWithPath.Count();
                            progressBarAll.Maximum = filesNames.Count();
                            progressBarAll.Value = 0;

                            if (comboBoxFormats.Text != "MP3"
                                && comboBoxFormats.Text != "AVI"
                                && comboBoxFormats.Text != "FLV"
                                && comboBoxFormats.Text != "MP4"
                                && comboBoxFormats.Text != "MKV")
                            {
                                Convert(anotherFormat);
                            }
                            else if (comboBoxFormats.SelectedItem.ToString() == "MP3")
                            {
                                Convert(Mp3);
                            }
                            else if (comboBoxFormats.SelectedItem.ToString() == "MKV")
                            {
                                Convert(Mkv);
                            }
                            else if (comboBoxFormats.SelectedItem.ToString() == "AVI")
                            {
                                Convert(Avi);
                            }
                            else if (comboBoxFormats.SelectedItem.ToString() == "FLV")
                            {
                                Convert(Flv);
                            }
                            else if (comboBoxFormats.SelectedItem.ToString() == "MP4")
                            {
                                Convert(Mp4);
                            }

                            System.Windows.MessageBox.Show("Waiting Complete");

                            buttonStart.BackColor = System.Drawing.SystemColors.ActiveCaption;
                        }
                        else
                        {
                            System.Windows.MessageBox.Show("Select format please!");
                        }
                    }
                    else
                    {
                        System.Windows.MessageBox.Show("Add files please!");
                    }
                }
            }

            catch (Exception)
            {
                //MessageBox.Show("Select files please!");
            }
        }

        private void Convert(string Mp3)
        {
            int countFiles = 0;

            foreach (var file in filesNames)
            {
                string[] fileName = file.Split('\\');
                string fileNewFormat = string.Empty;
                string file2 = fileName[fileName.Length - 1];
                string[] arrNewFile = file.Split('.');

                for (int j = 0; j < arrNewFile.Length - 1; j++)
                {
                    fileNewFormat += arrNewFile[j];
                    if (j < arrNewFile.Length - 2)
                    {
                        fileNewFormat += '.';
                    }
                }

                //For .NotifyOnProgress()
                //==============================================================================
                //Action<double> progressHandler = new Action<double>(p =>
                //{
                //    //progress value from 0 to 100
                //    Debug.WriteLine(p);
                //});

                //ShellObject shell = ShellObject.FromParsingName(pathWithFile);
                //// alternatively: shell.Properties.GetProperty("System.Media.Duration");
                //IShellProperty prop = shell.Properties.System.Media.Duration;
                //// Duration will be formatted as 00:44:08
                //string duration = prop.FormatForDisplay(PropertyDescriptionFormatOptions.None);

                //TimeSpan ts = TimeSpan.Parse(duration);
                //==============================================================================

                fileNewFormat += Mp3;
                destination = comboBoxDestination.Text;

                string output2 = Path.Combine($"{destination}\\{fileNewFormat}");
                string inputVideoPath = allFilesWithPath[countFiles].ToString();//fileWithPath;


                FFMpegArguments(output2, inputVideoPath);

                countFiles++;
                progressBarAll.Value = countFiles;
                labelItems.Text = $"Items: {countFiles}/{filesNames.Count()}";
            }
        }

        private static void FFMpegArguments(string output2, string inputVideoPath)
        {
            FFMpegCore.FFMpegArguments
                .FromFileInput(inputVideoPath)
                .OutputToFile(output2)
                //.NotifyOnProgress(progressHandler, ts)
                .ProcessSynchronously();
        }

        //private void Clear()
        //{
        //    filesNames.Clear();
        //    richTextBoxItems.Clear();
        //    pathToAddFiles = string.Empty;
        //    destination = string.Empty;
        //    pathWithFiles = null!;
        //}

        private void buttonClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }
        private void ClearAll()
        {
            richTextBoxItems.Clear();
            allFilesWithPath.Clear();
            filesNames.Clear();
            textBoxURL.Clear();
            clearAllButton = true;
            progressBarAll.Value = 0;
            labelItems.Text = "Items:";
            buttonDownloadURL.BackColor = Color.White;
            //comboBoxDestination.Text = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        }

        private async void buttonDownloadURL_Click(object sender, EventArgs e)
        {
            string videoURL = textBoxURL.Text;

            string outputDir = comboBoxDestination.Text;

            try
            {
                if (textBoxURL.Text != "")
                {
                    if (comboBoxDestination.Text != "")
                    {
                        buttonDownloadURL.BackColor = Color.Red;

                        //await Utils.DownloadYtDlp();   // downloads yt-dlp.exe to current folder
                        //await Utils.DownloadFFmpeg();

                        progressBarAll.Maximum = 0;
                        progressBarAll.Minimum = 0;
                        progressBarAll.Maximum = 100;

                        var ytdl = new YoutubeDL();

                        ytdl.OutputFolder = outputDir;

                        var result = await ytdl.RunVideoDownload(videoURL
                        //progress: new Progress<YoutubeDLSharp.DownloadProgress>((p) =>
                        //{
                        //    //progressBarAll.Value += (int)p.Progress; //NOT WORKING!
                        //})
                        );

                        //File.WriteAllBytes(outputDir + "\\" + removedDiacriticsString, video.GetBytes());

                        System.Windows.MessageBox.Show("Download Success!");

                        buttonDownloadURL.BackColor = System.Drawing.SystemColors.ActiveCaption;
                    }
                    else
                    {
                        System.Windows.MessageBox.Show("Choice a distination directory!");
                    }
                }
                else
                {
                    System.Windows.MessageBox.Show("Enter URL please!");
                }

            }
            catch (Exception)
            {
                System.Windows.MessageBox.Show("Download Unsuccess!");

                buttonDownloadURL.BackColor = Color.White;
            }

        }
        public string RemoveDiacritics(string text)
        {
            var normalized = text.Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder();

            foreach (var ch in normalized)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(ch);
                }
            }

            return builder.ToString().Normalize(NormalizationForm.FormC);
        }
        private void buttonSameDIR_Click(object sender, EventArgs e)
        {
            if (pathToAddFiles != string.Empty)
            {
                comboBoxDestination.Text = pathToAddFiles;
            }
        }

        private void comboBoxDestination_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBoxFormats.Text = "MP3";
        }

        private void comboBoxFormats_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
    }
}