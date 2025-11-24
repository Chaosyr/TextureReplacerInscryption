using System.Collections.Generic;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using System.IO;

namespace TextureReplacer.Utility.CSVs
{
	public class ParseCSVClass
	{
		/// <summary>
		/// Parses the CSV of the associated type from the passed in path.
		/// </summary>
		/// <param name="path">The path in which the CSV comes from, provide the full path when using.</param>
		/// <returns>A list of the associated type of records from the parsed CSV.</returns>
		/// <remarks>This code is provided by Creator/Chaosyr/SaxbyMod/The Stoat Lord.</remarks>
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