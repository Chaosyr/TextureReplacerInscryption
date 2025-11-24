using System.Collections.Generic;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using System.IO;

namespace TextureReplacer.Utility.CSVs
{
	public class ParseCSVClass
	{
		public static List<T> ParseCSV<T> (string path)
		{
			CsvConfiguration config = new CsvConfiguration(CultureInfo.InvariantCulture)
			{
				LineBreakInQuotedFieldIsBadData = true,
				HasHeaderRecord = false
			};
			
			using StreamReader reader = new StreamReader(path);
			using CsvReader parser = new CsvReader(reader, config);
			
			return new List<T>(parser.GetRecords<T>());
		}
	}
}