using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ViewModle
{
    public class CityDB : BaseDB
    {
        

        public override BaseEntity CreateEntity()
        {
            return new City();
        }


        public CityList SelectAll()
        {

            command.CommandText = "SELECT * FROM City";
            

            CityList cities = new CityList(base.Select());
            return cities;
        }




        public void Insert(City city)

        {
            string text = string.Format("INSERT into City (CityName) values " + " (N'{0}')", city.CityName);
            city.Id = LastId;
            base.SaveChanges(text);
        }

        public void Update(City city)
        {
            string sqlText = "UPDATE City set CityName=N'" + city.CityName + "' WHERE Id=" + city.Id;
            base.SaveChanges(sqlText);
        }

        public City SelectByID(int id)
        {
            command.CommandText = "SELECT * FROM Cities WHERE Cities.ID = " + id + "";
            CityList citiesL = new CityList(base.Select());
            if (citiesL.Count > 0)
                return citiesL[0];
            return null;
        }

        public override BaseEntity CreateModel(BaseEntity be)
        {
            City c = be as City;
            c.Id = (int)reader["Id"];
            c.CityName = reader["CityName"].ToString();
            return c;
        }




    }
}

