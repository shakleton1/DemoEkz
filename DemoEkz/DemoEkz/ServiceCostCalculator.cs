using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DemoEkz
{
    public class ServiceCostCalculator
    {
        private readonly string _connectionString;

        public ServiceCostCalculator(string connectionString)
        {
            _connectionString = connectionString;
        }

        public decimal CalculateServiceCost(int serviceId)
        {
            try
            {
                decimal materialCost = 0;
                decimal laborCost = 0;

                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    // Материалы: сумма (расход * цена за единицу)
                    string materialQuery = @"SELECT sm.ConsumptionRate, m.CostPerUnit
                        FROM ServiceMaterials sm
                        JOIN Materials m ON sm.MaterialID = m.MaterialID
                        WHERE sm.ServiceID = @ServiceID";
                    using (var cmd = new SqlCommand(materialQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@ServiceID", serviceId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.HasRows)
                                return -1;
                            while (reader.Read())
                            {
                                decimal rate = reader.GetDecimal(reader.GetOrdinal("ConsumptionRate"));
                                decimal costPerUnit = reader.GetDecimal(reader.GetOrdinal("CostPerUnit"));
                                materialCost += rate * costPerUnit;
                            }
                        }
                    }

                    // Трудозатраты: коэффициент сложности * минимальная стоимость
                    string laborQuery = @"SELECT st.ComplexityCoefficient, s.MinCostForPartner
                        FROM Services s
                        JOIN ServiceTypes st ON s.ServiceTypeID = st.ServiceTypeID
                        WHERE s.ServiceID = @ServiceID";
                    using (var cmd = new SqlCommand(laborQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@ServiceID", serviceId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.HasRows)
                                return -1;
                            reader.Read();
                            decimal complexity = reader.GetDecimal(reader.GetOrdinal("ComplexityCoefficient"));
                            decimal minCost = reader.GetDecimal(reader.GetOrdinal("MinCostForPartner"));
                            laborCost = complexity * minCost;
                        }
                    }
                }
                return materialCost + laborCost;
            }
            catch
            {
                return -1;
            }
        }
    }
}
