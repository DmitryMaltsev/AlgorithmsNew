using Android_Silver.Entities;
using Android_Silver.Entities.ExcelEntities;
using Android_Silver.Services;


using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Android_Silver.ViewModels
{
    public class CalibrationPageViewModel : BindableBase
    {
        ExcelService _excelService { get; set; }
        private ObservableCollection<BaseEntity> _baseEntities;
        public ObservableCollection<BaseEntity> BaseEntities
        {
            get { return _baseEntities; }
            set
            {
                _baseEntities = value;
                OnPropertyChanged(nameof(BaseEntities));
            }
        }

        private BaseEntity _cBaseEntity;
        public BaseEntity CBaseEntity
        {
            get { return _cBaseEntity; }
            set
            {
                _cBaseEntity = value;
                OnPropertyChanged(nameof(CBaseEntity));
            }
        }


        public CalibrationPageViewModel()
        {
            _excelService = DIContainer.Resolve<ExcelService>();
            string path = "E:\\Projects\\Algoritms\\AlgorithmsNewBase\\Android Silver\\Docs\\Калибровка_чеклист.xlsx";
            string sheet = "Матрица установок";
            string range = "A5:DA16";
            _baseEntities = new();
            List<List<string>> baseData = _excelService.GetCellsValue(path, sheet, range);
            SetBaseDatasValue(baseData);
            sheet = "Профили рекуператора";
            range = "A5:B16";
            List<List<string>> recupProfiles = _excelService.GetCellsValue(path, sheet, range);
            sheet = "Проверяющие";
            range = "A1:A40";
            List<List<string>> names = _excelService.GetCellsValue(path, sheet, range);
        }
        void SetBaseDatasValue(List<List<string>> bData)
        {
            List<string> ids = bData[0];
            List<string> names = bData[1];
            BaseEntities = new();
            for (int i = 2; i < bData.Count; i++)
            {
                BaseEntities.Add(SetBaseDataValue(ids, names, bData[i]));
            }
            CBaseEntity = BaseEntities[0];
        }

        BaseEntity SetBaseDataValue(List<string> ids, List<string> names, List<string> data)
        {
            BaseEntity baseEntity = new();
            baseEntity.Model = new ExcelEntity<string>() { ID = int.Parse(ids[0]), Title = names[0], Value = data[0] };
            baseEntity.ExcelEntities = new();
            for (int i = 1; i < data.Count; i++)
            {
                baseEntity.ExcelEntities.Add(new ExcelEntity<float>()
                { ID = int.Parse(ids[i]), Title = names[i], Value = float.Parse(data[i], CultureInfo.InvariantCulture) });
            }
            return baseEntity;
        }
    }
}
