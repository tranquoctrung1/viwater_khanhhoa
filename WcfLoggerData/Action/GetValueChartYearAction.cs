using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using WcfLoggerData.ConnectDB;
using WcfLoggerData.Models;

namespace WcfLoggerData.Action
{
    public class GetValueChartYearAction
    {
        public IEnumerable<SettingRangeMoney> GetRangeMoneyByDate(DateTime date)
        {
            List<SettingRangeMoney> result = new List<SettingRangeMoney>();

            Connect connect = new Connect();

            string sday = date.ToString("yyyy-MM-dd");
            try
            {
                string store = "p_GetRangeMoneyByDate";

                connect.Connected();
                SqlCommand cmd = connect.ExcuteStoreProceduce(store);
                cmd.Parameters.Add(
                  new SqlParameter("@date", sday));
                SqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    SettingRangeMoney d = new SettingRangeMoney();

                    d.RangeMax = (int)rd["RangeMax"];
                    d.RangeMin = (int)rd["RangeMin"];
                    d.Money = (double)rd["Money"];
                    d.UpdateAt = (DateTime)rd["UpdateAt"];

                    result.Add(d);
                }

            }
            catch (SqlException ex)
            {

            }
            finally
            {
                connect.DisConnected();
            }
            return result;
        }

        public double CacuMoneyByRange(int index, double totalMoney, double newValue, List<SettingRangeMoney> tb, double usedValue)
        {

            if ((newValue - tb[index].RangeMax > 0) && (index < tb.Count() - 1))
            {
                var restValue = usedValue - (newValue - tb[index].RangeMax);
                totalMoney += restValue * tb[index].Money;
                usedValue -= restValue;
                index++;
                CacuMoneyByRange(index, totalMoney, newValue, tb, usedValue);
            }
            else
            {
                totalMoney += usedValue * tb[index].Money;
            }
            return totalMoney;
        }

        public double CacuMoney(int index, double newValue, double oldVaLue, DateTime dbDate)
        {
            double totalMoney = 0;
            var usedValue = newValue - oldVaLue;
            var tb = GetRangeMoneyByDate(dbDate).ToList();
            if (newValue - tb[0].RangeMax > 0)
            {
                totalMoney = CacuMoneyByRange(index, totalMoney, newValue, tb, usedValue);
            }
            else
            {
                totalMoney += usedValue * tb[0].Money;
            }
            return totalMoney;
        }

        public IEnumerable<ValueChartDay> GetValueDay(int index, double totalMoney, List<ValueChartDay> result)
        {
            List<ValueChartDay> lst = new List<ValueChartDay>();
            List<ValueChartDay> lastLst = new List<ValueChartDay>();
            int z = 0;
            for (var i = 0; i < result.Count(); i++)
            {

                if (((result[0].TimeStamp.Month != result[i].TimeStamp.Month && result[0].TimeStamp.Year <= result[i].TimeStamp.Year) ||
                                            (result[0].TimeStamp.Month == result[i].TimeStamp.Month && result[0].TimeStamp.Year < result[i].TimeStamp.Year)))
                {
                    if (i > 0)
                    {

                        var lastTime = new DateTime(result[i - 1].TimeStamp.Year, result[i - 1].TimeStamp.Month, 1);
                        var currTime = new DateTime(result[i].TimeStamp.Year, result[i].TimeStamp.Month, 1);
                        if (currTime > lastTime)
                        {
                            ValueChartDay d = new ValueChartDay();
                            d.Value = result[i].Value - result[i - 1].Value;
                            d.TimeStamp = result[i].TimeStamp;
                            z = i;
                            lst.Add(d);
                        }
                        else
                        {
                            if (z > 0)
                            {
                                ValueChartDay d = new ValueChartDay();
                                d.Value = result[i].Value - result[z - 1].Value;
                                d.TimeStamp = result[i].TimeStamp;
                                lst.Add(d);
                            }
                            else
                            {
                                ValueChartDay d = new ValueChartDay();
                                d.Value = result[i].Value - result[0].Value;
                                d.TimeStamp = result[i].TimeStamp;
                                lst.Add(d);
                            }

                        }

                    }
                }
                else
                {
                    ValueChartDay d = new ValueChartDay();
                    d.Value = result[i].Value;
                    d.TimeStamp = result[i].TimeStamp;
                    lst.Add(d);
                }
            }
            for (var i = 0; i < lst.Count(); i++)
            {
                if (i == 0)
                {
                    ValueChartDay d = new ValueChartDay();
                    d.Value = lst[i].Value;
                    d.TimeStamp = lst[i].TimeStamp;
                    d.Income = CacuMoney(index, lst[i].Value, 0, lst[i].TimeStamp);
                    lastLst.Add(d);
                }
                else
                {
                    var lastTime = new DateTime(lst[i - 1].TimeStamp.Year, lst[i - 1].TimeStamp.Month, 1);
                    var currTime = new DateTime(lst[i].TimeStamp.Year, lst[i].TimeStamp.Month, 1);
                    if (currTime > lastTime)
                    {
                        index = 0;
                        totalMoney = 0;
                        ValueChartDay d = new ValueChartDay();
                        d.Value = lst[i].Value;
                        d.TimeStamp = lst[i].TimeStamp;
                        d.Income = CacuMoney(index, lst[i].Value, 0, result[i].TimeStamp);
                        lastLst.Add(d);
                    }
                    else
                    {
                        ValueChartDay d = new ValueChartDay();
                        d.Value = lst[i].Value - lst[i - 1].Value;
                        d.TimeStamp = lst[i].TimeStamp;
                        d.Income = CacuMoney(index, lst[i].Value, lst[i - 1].Value, lst[i].TimeStamp);
                        lastLst.Add(d);
                    }

                }
                totalMoney = 0;
            }
            index = 0;
            return lastLst;
        }
        public ValueChartMonth GetValueYear(int index, double totalMoney, string channelId, int dtmonth, int dtyear)
        {
            List<ValueChartDay> result = new List<ValueChartDay>();

            DateTime ds = new DateTime(dtyear, dtmonth, 1, 0, 0, 0);
            DateTime de = ds.AddYears(1).AddSeconds(-1);

            Connect connect = new Connect();


            double countIncome = 0;
            double countValue = 0;
            try
            {
                string store = "p_GetGenerationIncome_Day";

                connect.Connected();

                SqlCommand cmd = connect.ExcuteStoreProceduce(store);
                cmd.Parameters.Add(
                  new SqlParameter("@channelId", channelId));
                cmd.Parameters.Add(
                   new SqlParameter("@starDate", ds));
                cmd.Parameters.Add(
                    new SqlParameter("@endDate", de));
                SqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    ValueChartDay d = new ValueChartDay();

                    d.TimeStamp = (DateTime)rd["TimeStamp"];
                    if (rd["Value"] != DBNull.Value)
                    {
                        d.Value = (double)rd["Value"];
                    }
                    result.Add(d);
                }

            }
            catch(SqlException ex)
            {

            }
            finally
            {
                connect.DisConnected();
            }
            var lastLst = GetValueDay(index, totalMoney,result).Where(x => x.TimeStamp.Year == dtyear).ToList();
            foreach (var item in lastLst)
            {
                countIncome += item.Income;
                countValue += item.Value;
            }
            ValueChartMonth data = new ValueChartMonth();
            data.TimeStamp = dtyear.ToString();
            data.Value = countValue;
            data.Income = countIncome;
            return data;

        }

        public IEnumerable<ValueChartMonth> GetValueChartYear(int index, double totlaMoney, string channelId, string date)
        {
            DateTime dStart = DateTime.FromOADate(double.Parse(date.Replace('_', '.')));
            string sday = dStart.ToShortDateString();
            DateTime ds = DateTime.Parse(sday);

            List<ValueChartMonth> lst = new List<ValueChartMonth>();
            List<ValueChartMonth> lastLst = new List<ValueChartMonth>();
            for (int i = 0; i <= 10; i++)
            {
                ValueChartMonth d = new ValueChartMonth();
                string timeStamp;
                double countValue = 0;
                double countIncome = 0;
                var newyear = ds.Date.AddYears(i - 10);
                var dtyear = newyear.Year;
                var dtmonth = 1;
                var result = GetValueYear(index, totlaMoney, channelId, dtmonth, dtyear);
                lst.Add(result);
                foreach (var item in lst)
                {
                    countValue += item.Value;
                    countIncome += item.Income;
                    timeStamp = item.TimeStamp;
                }
                d.Income = countIncome;
                d.Value = countValue;
                d.TimeStamp = newyear.Year.ToString();
                lastLst.Add(d);
            }
            return lastLst;
        }
    }
}