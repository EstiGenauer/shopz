using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class CityList:List<City>
    {
        public CityList() { }
        public CityList(IEnumerable<City> list) : base(list) { }
        public CityList(IEnumerable<BaseEntity> list) : base(list.Cast<City>().ToList()) { }


        public CityList(List<Dictionary<string, object>> rows)
        {
            foreach (var row in rows)
            {
                City c = new City
                {
                    Id = (int)row["Id"],
                    CityName = row["CityName"].ToString()
                };
                this.Add(c);
            }
        }

    }
}
