using ClosedXML.Excel;

namespace Android_Silver.Services
{
    public class ExcelService
    {
        public (List<List<string>>,string) GetCellsValue(string path, string sheetName, string rangeAddress)
        {
            List<List<string>> values2List = new();
            string message = "ok";
            try
            {
                using (var workBook = new XLWorkbook(path))
                {
                    if (workBook.Worksheets.TryGetWorksheet(sheetName, out IXLWorksheet sheet))
                    {
                        IXLRange range = sheet.Range(rangeAddress);
                        foreach (IXLRangeRow row in range.RowsUsed())
                        {
                            List<string> valuesList = new List<string>();
                            foreach (var cell in row.CellsUsed())
                            {
                                valuesList.Add(cell.Value.ToString());
                            }
                            values2List.Add(valuesList);
                        }
                    }
                    ;
                }
            }
            catch (Exception ex)
            {

                message = ex.Message;

            }
 
            return (values2List, message);
        }

        public string SetCellsValue(string path, string sheetName, string rangeAddress, List<List<string>> data)
        {
            string message = "ok";
            try
            {
                using(var workBook = new XLWorkbook())
                {
                    var worksheet = workBook.Worksheets.Add(sheetName);
                    worksheet.Cell(rangeAddress).InsertData(data);
                    worksheet.Columns().AdjustToContents();
                    workBook.SaveAs(path);
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return message;
        }
    }
}
