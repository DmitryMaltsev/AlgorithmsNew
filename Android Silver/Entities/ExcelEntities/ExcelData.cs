using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Android_Silver.Entities.ExcelEntities
{
    internal class ExcelData
    {
        internal string DataMatrixSheet { get; private set; } = "Матрица установок";
        internal string DataMatrixRange { get; private set; } = "A5:EA50";

        internal string ReportResultRange { get; private set; } = "A1:C200";
        internal string NameSheet { get; private set; } = "Проверяющие";
        internal string NamesRange { get; private set; } = "A1:A40";
        internal string CalibrateName { get; private set; } = "Калибровка_чеклист.xlsx";
        internal string CalibrateFileName { get; private set; } = "Calibrate";
        internal string ReportName { get; private set; } = "Калибровочные данные.xlsx";

    }
}
