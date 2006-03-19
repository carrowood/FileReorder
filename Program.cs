using System;
using System.IO;
using System.Reflection;

namespace FileReorder
{
	/// <summary>
	/// Summary description for Class1.
	/// </summary>
	class Class1
	{
		public Class1()
		{
			string currentExecutingAssemblyName = Assembly.GetExecutingAssembly().GetName().Name + ".exe";

			//			Console.WriteLine("currentExecutingAssemblyName: " + currentExecutingAssemblyName);


			Console.WriteLine("Directory.GetCurrentDirectory: " + Directory.GetCurrentDirectory());
			DirectoryInfo dirInfo = new DirectoryInfo(Directory.GetCurrentDirectory());
			FileInfo[] files = dirInfo.GetFiles();
			Console.WriteLine("Total number of files: " + files.Length);
			foreach (FileInfo f in files)
			{
				//				Console.WriteLine("Name is : {0}", f.Name);
				//				Console.WriteLine("Length of the file is : {0}", f.Length);
				//				Console.WriteLine("Creation time is : {0}", f.CreationTime);
				//				Console.WriteLine("Attributes of the file are : {0}",
				//					f.Attributes.ToString());

				if (f.Name.ToLower() != currentExecutingAssemblyName.ToLower())
				{
					DateTime time = f.LastWriteTime;
					string filePrefix = time.ToString("yyyyMMddhhmmss-");
					//				Console.WriteLine("newDirName:" + newDirName);

					//if (!Directory.Exists(dirInfo.FullName + @"\" + newDirName))
					//{
					//    Console.WriteLine("Creating sub-directory: " + newDirName);
					//    dirInfo.CreateSubdirectory(newDirName);
					//}

					try
					{
						f.MoveTo(filePrefix + f.Name);
						Console.WriteLine("File moved: " + f.Name);
					}
					catch (Exception ex)
					{
						Console.WriteLine("Could not move file: " + ex.Message);
					}
				}


			}
		}


		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main(string[] args)
		{
			try
			{
				Class1 c = new Class1();
			}
			finally
			{
				Console.WriteLine("Press the ENTER key to continue...");
				Console.ReadLine();
			}
		}
	}
}
