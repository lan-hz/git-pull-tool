using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace gitPull
{
    internal class Program
    {
        private const string def = "checkout .";
        private const string chec = "checkout develop";
        private const string pull = "pull";
        private const string configFileName = "config.txt";

        [STAThread]
        private static void Main(string[] args) => getPath();

        private static void getPath()
        {
            List<string> directories = new List<string>();
            string configPath = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), configFileName);

            // 尝试从配置文件读取路径列表
            if (File.Exists(configPath))
            {
                try
                {
                    string[] lines = File.ReadAllLines(configPath);
                    foreach (string line in lines)
                    {
                        string path = line.Trim();
                        if (Directory.Exists(path))
                        {
                            directories.Add(path);
                        }
                        else if (!string.IsNullOrEmpty(path))
                        {
                            Console.WriteLine($"配置文件中的路径无效: {path}");
                        }
                    }
                    Console.WriteLine($"从配置文件读取了 {directories.Count} 个目录");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"读取配置文件时出错: {ex.Message}");
                }
            }

            // 如果配置文件不存在或没有有效路径，使用文件夹选择对话框
            if (directories.Count == 0)
            {
                FolderBrowserDialog folderBrowser = new FolderBrowserDialog();
                folderBrowser.Description = "请选择要处理的目录";
                if (folderBrowser.ShowDialog() == DialogResult.OK)
                {
                    Console.WriteLine("选择的目录: " + folderBrowser.SelectedPath);
                    directories.Add(folderBrowser.SelectedPath);

                    // 将选择的路径保存到配置文件
                    try
                    {
                        File.WriteAllLines(configPath, directories);
                        Console.WriteLine("路径已保存到配置文件");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"保存配置文件时出错: {ex.Message}");
                    }
                }
            }

            // 处理所有目录
            if (directories.Count > 0)
            {
                foreach (string directory in directories)
                {
                    Console.WriteLine($"处理目录: {directory}");
                    Console.WriteLine("");

                    // 获取子目录并执行Git命令
                    string[] subDirectories = Directory.GetDirectories(directory);
                    foreach (string subDirectory in subDirectories)
                    {
                        Console.WriteLine(subDirectory);
                        ExecuteGitCommand(subDirectory, def);
                        ExecuteGitCommand(subDirectory, chec);
                        ExecuteGitCommand(subDirectory, pull);
                    }

                    Console.WriteLine("");
                }
            }
            else
            {
                Console.WriteLine("未选择有效目录");
            }

            Console.WriteLine("按任意键继续...");
            Console.ReadKey();
        }

        public static void ExecuteGitCommand(string workingDirectory, string gitCommand)
        {
            ProcessStartInfo processStartInfo = new ProcessStartInfo()
            {
                FileName = "git.exe",
                WorkingDirectory = workingDirectory,
                Arguments = gitCommand,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                UseShellExecute = false
            };
            Process process = new Process()
            {
                StartInfo = processStartInfo
            };
            process.Start();
            process.WaitForExit();
            string end = process.StandardOutput.ReadToEnd();
            Console.WriteLine($"结束日志：{end}");
            string err = process.StandardError.ReadToEnd();
            Console.WriteLine($"错误信息：{err}");

            process.Close();
        }
    }
}