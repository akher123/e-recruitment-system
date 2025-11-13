using Infinity.Ers.ApplicationService.SeviceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Admin.Api.Models
{
    public class BoardResultViewModel
    {

        public BoardResultModel BoardResult { get; set; }
        public List<BoardResultModel> BoardResults { get; set; }
        public List<SelectModel> Results
        {
            get
            {
             return new List<SelectModel> {
            new SelectModel() { Text="FIRST DIVISION",Value="1"},
            new SelectModel() { Text="SECOND DIVISION",Value="2"} ,
            new SelectModel() { Text="THIRD DIVISION",Value="3"},
            new SelectModel() { Text="GPA/CGPA IN SCALE 4",Value="4"},
            new SelectModel() { Text="GPA/CGPA IN SCALE 5",Value="5"}};
            }
        }

        public List<SelectModel> Examinations
        {
            get
            {
            return new List<SelectModel> {
            new SelectModel() { Text="S.S.C",Value="1"},
            new SelectModel() { Text="Dakhil",Value="2"} ,
            new SelectModel() { Text="S.S.C Vocational",Value="3"},
            new SelectModel() { Text="O Level/Cambrige",Value="4"},
            new SelectModel() { Text="S.S.C Equivalent",Value="5"}};
            }
        }

        public List<SelectModel> EducationBoards
        {
            get
            {
            return new List<SelectModel> {
            new SelectModel() { Text="Dhaka",Value="1"},
            new SelectModel() { Text="Comilla",Value="2"} ,
            new SelectModel() { Text="Rajshahi",Value="3"},
            new SelectModel() { Text="Jessore",Value="4"},
            new SelectModel() { Text="Chittagong",Value="5"},
             new SelectModel() { Text="Barisal",Value="6"},
            new SelectModel() { Text="Syllhet",Value="7"} ,
            new SelectModel() { Text="Dinajpur",Value="8"},
            new SelectModel() { Text="Madrasha",Value="9"},
            new SelectModel() { Text="Technical",Value="10"},
            new SelectModel() { Text="Cambridge International IGCE",Value="11"},
            new SelectModel() { Text="EDexcel International",Value="12"}
          };
            }
        }

        public List<SelectModel> Groups
        {
            get
            {
            return new List<SelectModel> {
            new SelectModel() { Text="SCIENCE",Value="1"},
            new SelectModel() { Text="HUMANITIES",Value="2"} ,
            new SelectModel() { Text="COMMERCE",Value="3"},
            new SelectModel() { Text="OTHERS",Value="9"} };
            }
        }

        public List<SelectModel> PassingYears
        {
            get
            {
                int fromYear = PortalConfig.YearFrom;
                int toYear = DateTime.Now.Year;
                List<SelectModel> years = new List<SelectModel>();
                for (int year = fromYear; year <= toYear; year++)
                {
                    SelectModel model = new SelectModel();
                    model.Text = year.ToString();
                    model.Value = year.ToString();
                    years.Add(model);
                }
                return years;
            }
        }

    }
}
