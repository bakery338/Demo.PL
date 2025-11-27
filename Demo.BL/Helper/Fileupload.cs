using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BL.Helper
{
    public static class Fileupload
    {
        public static string uploadFile( string folderName, IFormFile files)
        {
			try
			{
				string folderpath=Directory.GetCurrentDirectory()+@"\wwwroot\"+folderName;
				string filename=Guid.NewGuid()+Path.GetFileName(files.FileName);
				string finalpath=Path.Combine(folderpath,filename);

				using (var stram=new FileStream(finalpath,FileMode.Create))
				{
					files.CopyTo(stram);
				}

				return filename;
			}
			catch (Exception ex)
			{

				return ex.Message;
			}
        }

		public static void RemoveFile(string folderName,string filename) 
		{
		  var directory=Directory.GetCurrentDirectory()+@"\wwwroot\"+folderName+filename;

			if (File.Exists(directory)) 
			{
			   File.Delete(directory);
			}
		
		}
    }
}
