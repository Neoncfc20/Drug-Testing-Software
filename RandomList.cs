

using NPOI.HSSF.UserModel;
using NPOI.POIFS.Crypt.Dsig;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace Testing
{
    internal class RandomList
    {
        private static string s_filePath = "C:\\Users\\charriso\\Documents";

        /// <summary>
		/// Gets an Excel file and parses it.
		/// </summary>
        /// <param name="error">The error message returned if the parsing fails.</param>
        /// <param name="headers">The list of headers in the Excel file.</param>
        /// <param name="fileSelected">The Excel file selected to import.</param>
        /// <returns>The parsed Excel input</returns>
        public static string[,] GetAndParseExcel(out string error, out List<string> headers)
        {
            headers = new List<string>();

            if (!GetExcelFile(out string fileSelected, out error))
            {
                return null;
            }

            string tempLocation = GetTempLocation(fileSelected); // Using a temp location so the user can keep their Excel file open

            return ParseExcel(tempLocation, out headers);
        }

        /// <summary>
        /// Displays a popup for the user to select if they want a full replacement or not.
        /// </summary>
        /// <returns>If the full list should be replaced or not.</returns>
        internal static bool FullReplacementPopup()
        {
            DialogResult dialogResult = MessageBox.Show("Would you like to fully replace the list?", "Testing", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                return true;
            }
            else if (dialogResult == DialogResult.No)
            {
                return false;
            }
            return false;
        }

        /// <summary>
		/// Parses the Excel file to get the data.
		/// </summary>
		/// <param name="file">The Excel file being parsed.</param>
        /// <param name="headers">The list of headers for the Excel columsn</param>
        /// <returns>The parsed data in a 2d array.</returns>
        private static string[,] ParseExcel(string file, out List<string> headers)
        {
            XSSFWorkbook workbook;
            try
            {
                using (var fs = new FileStream(file, FileMode.Open, FileAccess.Read))
                {
                    workbook = new XSSFWorkbook(fs);
                }
            } 
            catch (Exception e) 
            {
                MessageBox.Show("Please close " + file + " and try to import again.");
                headers = null;
                return null;
            }

            ISheet sheet = workbook.GetSheetAt(0);
            int headerColumn = 0;
            headers = new List<string>();
            while (true)
            {
                if (sheet.GetRow(0).GetCell(headerColumn) == null)
                {
                    break;
                }
                headers.Add(sheet.GetRow(0).GetCell(headerColumn).StringCellValue);
                headerColumn++;
            }

            int inputs = headers.Count; // The number of columns in the Excel form

            string[,] output = new string[sheet.LastRowNum, inputs];
            for (int row = 1; row <= sheet.LastRowNum; row++)
            {
                if (sheet.GetRow(row) != null) //null is when the row only contains empty cells 
                {
                    for (int column = 0; column < inputs; column++) // Looping through the Excel file
                    {
                        var cell = sheet.GetRow(row).GetCell(column);
                        if (cell != null)
                        {
                            output[row - 1, column] = cell.ToString();
                        }
                        else
                        {
                            output[row - 1, column] = "";
                        }
                    }
                }
            }
            File.Delete(file); // Cleaning up the temp file
            return output;
        }

        public static bool GetExcelFile(out string file, out string error)
        {
            file = "";
            error = "";
            using (OpenFileDialog openFileDialog1 = new OpenFileDialog()) // Open an explorer tab to get the Excel file
            {
                openFileDialog1.InitialDirectory = s_filePath;
                openFileDialog1.Filter = "Excel Files|*.xls;*.xlsx;*.xlsm";
                openFileDialog1.FilterIndex = 2;
                openFileDialog1.RestoreDirectory = true;
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    file = openFileDialog1.FileName;
                }
            }

            if (file == "" || (!file.EndsWith(".xlsx") && !file.EndsWith(".xlsm") && !file.EndsWith(".xls")))
            {
                error = "Error: File not selected or invalid file type selected. Please select and Excel file.";
                return false;
            }

            return true;
        }

        private static string GetTempLocation(string fileLocation)
        {
            string name = Path.GetFileName(fileLocation);
            string tempLocation = Path.GetTempPath() + name;
            File.Copy(fileLocation, tempLocation, true);
            return tempLocation;
        }
    }
}
