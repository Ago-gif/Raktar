using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Raktar
{
	public static class Termekhelper
	{
		private static readonly string filePath = "raktar.txt";


		public static void SaveTermek(string termeknev, int egysagar, int darabszam)
		{
			string sor = $"{termeknev};{egysagar};{darabszam}";
			File.AppendAllLines(filePath, new[] { sor });
		}



	}
}
