using Newtonsoft.Json;

namespace BaseApplication.Ultils
{
    public static class StringExtensions
    {
        public static Dictionary<string, dynamic> ConvertSortObj(this string? sort)
        {
            Dictionary<string, dynamic> sortObject = new Dictionary<string, dynamic>();
            try
            {

                if (sort is not null)
                {
                    sortObject = JsonConvert.DeserializeObject<Dictionary<string, dynamic>>(sort) ?? sortObject;
                }
            }
            catch (Exception)
            {
            }
            if (sortObject.Count != 0)
            {
                return sortObject;
            }
            sortObject.Add("id", 1);
            return sortObject;
        }
        public static dynamic ConvertFilterObj(this string? filter)
        {
            dynamic? filterObj = null;
            try
            {
                if (filter is not null)
                {
                    filterObj = JsonConvert.DeserializeObject<dynamic>(filter);

                }

            }
            catch (Exception)
            {
            }
#pragma warning disable CS8603 // Possible null reference return.
            return filterObj;
#pragma warning restore CS8603 // Possible null reference return.
        }
    }
}
