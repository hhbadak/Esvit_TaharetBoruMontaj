using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class DataModel
    {
        private SqlConnection con;
        private SqlCommand cmd;
        private readonly string _connectionString = ConnectionStrings.ConStr; // ConnectionStrings sınıfındaki bağlantı dizesini kullanın.

        public DataModel()
        {
            con = new SqlConnection(_connectionString);
            cmd = con.CreateCommand();
        }

        #region Personal Metot
        public Employee personalLogin(string username, string password)
        {
            Employee model = new Employee();
            try
            {
                cmd.CommandText = "SELECT Kimlik FROM kullanici_liste WHERE kullanici_adi = @uName AND sifre = @password";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@uName", username);
                cmd.Parameters.AddWithValue("@password", password);
                con.Open();
                int id = Convert.ToInt32(cmd.ExecuteScalar());
                if (id > 0)
                {
                    model = getPersonal(id);
                }
                return model;

            }
            catch
            {
                return null;
            }
            finally { con.Close(); }
        }

        public Employee getPersonal(int id)
        {
            try
            {
                Employee model = new Employee();
                cmd.CommandText = "SELECT Kimlik, kullanici_adi, sifre, ad_soyad, durum, pcAd, versiyon, KisaAd, Departman \r\nFROM kullanici_liste\r\nWHERE Kimlik = @id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", id);
                if (con.State != System.Data.ConnectionState.Open)
                {
                    con.Open();
                }
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    model.ID = Convert.ToInt32(reader["Kimlik"]);
                    model.Username = reader.GetString(1);
                    model.Password = reader.GetString(2);
                    model.NameSurname = reader.GetString(3);
                    model.Status = reader.GetByte(4);
                    model.PcName = reader.GetString(5);
                    model.Version = reader.GetString(6);
                    model.ShortName = reader.GetString(7);
                    model.Department = reader.GetString(8);
                }
                return model;
            }
            catch
            {
                return null;
            }
            finally { con.Close(); }
        }
        #endregion
        public bool isProductExists(string barcode)
        {
            try
            {
                cmd.CommandText = "SELECT COUNT(*) FROM Products WHERE Barcode = @barcode";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@barcode", barcode);
                con.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
            catch
            {
                return false;
            }
            finally
            {
                con.Close();
            }
        }
        public List<Products> getBarcodeQuality(string barcode)
        {
            List<Products> pr = new List<Products>();
            try
            {
                cmd.CommandText = "SELECT ID, Quality FROM Products WHERE Barcode = @barcode";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@barcode", barcode);
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Products model = new Products
                        {
                            ID = Convert.ToInt32(reader["ID"]),
                            QualityID = Convert.ToInt32(reader["Quality"])
                        };
                        pr.Add(model);
                    }
                }
                return pr;
            }
            catch
            {
                return null;
            }
            finally
            {
                con.Close();
            }
        }

        public bool updateProductAndStoning(DataAccessLayer.Kalite_TaharetBoruMontaj taharet)
        {
            try
            {
                // Önce Products tablosunu güncelle
                cmd.CommandText = "UPDATE Products SET Quality = @quality, Fault = 46 WHERE Barcode = @barcode";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@quality", taharet.QualityID);
                cmd.Parameters.AddWithValue("@barcode", taharet.Barcode);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                // Ardından Kalite_TaharetBoruMontaj tablosuna kaydı ekle
                cmd.CommandText = "INSERT INTO kalite_TaharetBoruMontaj(Barcode, QualityID, DateTime, QualityPersonalID) VALUES(@barcode, @quality, FORMAT(@date, 'yyyy-MM-dd HH:mm:ss'), @qpid)";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@barcode", taharet.Barcode);
                cmd.Parameters.AddWithValue("@quality", taharet.QualityID);
                cmd.Parameters.AddWithValue("@date", taharet.Datetime);
                cmd.Parameters.AddWithValue("@qpid", taharet.QualityPersonalID);

                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                con.Close();
            }
        }

        #region Products Metot

        public DataAccessLayer.Kalite_TaharetBoruMontaj getProductDetails(string barcode)
        {
            try
            {
                cmd.CommandText = "SELECT Quality, FROM Products WHERE Barcode = @barcode";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@barcode", barcode);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                DataAccessLayer.Kalite_TaharetBoruMontaj model = new DataAccessLayer.Kalite_TaharetBoruMontaj();
                if (reader.Read())
                {
                    model.QualityID = reader.GetByte(0);
                }
                return model;
            }
            catch
            {
                return null;
            }
            finally
            {
                con.Close();
            }
        }

        public bool updateProductQuality(DataAccessLayer.Kalite_TaharetBoruMontaj taharet)
        {
            try
            {
                cmd.CommandText = "UPDATE Products SET Quality = @quality, Fault = 46 WHERE Barcode=@barcode";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@Quality", taharet.QualityID);
                cmd.Parameters.AddWithValue("@barcode", taharet.Barcode);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally { con.Close(); }
        }

        #endregion

        #region Stoning Metot

        public bool isBarcodeExists(string barcode)
        {
            try
            {
                cmd.CommandText = "SELECT COUNT(*) FROM kalite_TaharetBoruMontaj WHERE Barcode = @barcode";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@barcode", barcode);
                con.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
            catch
            {
                return false;
            }
            finally
            {
                con.Close();
            }
        }

        public List<Kalite_TaharetBoruMontaj> logEntryListStoning(Kalite_TaharetBoruMontaj filter)
        {
            List<Kalite_TaharetBoruMontaj> rt = new List<Kalite_TaharetBoruMontaj>();
            try
            {
                cmd.CommandText = @"SELECT kt.ID, kt.Barcode, klt.tanim, rlt.Name, kt.DateTime, kl.ad_soyad  
FROM kalite_TaharetBoruMontaj AS kt
JOIN kalite_liste AS klt ON klt.Kimlik = kt.QualityID
LEFT JOIN kalite_TaharetBoruMontajHata AS rlt ON rlt.ID = kt.ResultID
JOIN kullanici_liste AS kl ON kl.Kimlik = kt.QualityPersonalID
WHERE CAST(kt.DateTime AS DATE) = CAST(GETDATE() AS DATE)";

                cmd.Parameters.Clear();

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Kalite_TaharetBoruMontaj model = new Kalite_TaharetBoruMontaj
                        {
                            ID = reader.GetInt32(0),
                            Barcode = reader.GetString(1),
                            Quality = reader.GetString(2),
                            Result = reader.IsDBNull(3) ? "-" : reader.GetString(3),
                            Datetime = reader.GetDateTime(4),
                            QualityPersonal = reader.GetString(5),
                        };
                        rt.Add(model);
                    }
                }
                return rt;
            }
            catch
            {
                return null;
            }
            finally
            {
                con.Close();
            }
        }

        public bool createTaharetBoruMontaj(DataAccessLayer.Kalite_TaharetBoruMontaj taharet)
        {
            try
            {
                cmd.CommandText = "INSERT INTO kalite_TaharetBoruMontaj(Barcode, QualityID, ResultID, DateTime, QualityPersonalID) VALUES(@barcode, @quality, @resultid, FORMAT(@date, 'yyyy-MM-dd HH:mm:ss'), @qpid)";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@barcode", taharet.Barcode);
                cmd.Parameters.AddWithValue("@quality", taharet.QualityID);
                cmd.Parameters.AddWithValue("@resultid", (object)taharet.ResultID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@date", taharet.Datetime);
                cmd.Parameters.AddWithValue("@qpid", taharet.QualityPersonalID);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                con.Close();
            }
        }

        #endregion

        #region Quality List Metot

        public List<QualityList> getQualityList()
        {
            List<QualityList> qualityList = new List<QualityList>();
            try
            {
                cmd.CommandText = "SELECT Kimlik, tanim FROM kalite_liste ORDER BY Kimlik";
                cmd.Parameters.Clear();
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        QualityList model = new QualityList
                        {
                            ID = reader.GetInt32(0),
                            Name = reader.GetString(1)
                        };
                        qualityList.Add(model);
                    }
                }
                return qualityList;
            }
            catch
            {
                return null;
            }
            finally
            {
                con.Close();
            }
        }

        #endregion

        #region Result List Metot

        public List<ResultList> getResultList()
        {
            List<ResultList> resultList = new List<ResultList>();
            try
            {
                cmd.CommandText = "SELECT ID, Name FROM kalite_TaharetBoruMontajHata ORDER BY ID";
                cmd.Parameters.Clear();
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ResultList model = new ResultList
                        {
                            ID = reader.GetInt32(0),
                            Name = reader.GetString(1)
                        };
                        resultList.Add(model);
                    }
                }
                return resultList;
            }
            catch
            {
                return null;
            }
            finally
            {
                con.Close();
            }
        }

        #endregion

        #region Result Metot

        public bool isThereResult(int id)
        {
            try
            {
                cmd.CommandText = "SELECT Kimlik FROM kalite_liste WHERE Kimlik = @id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    return true;
                }

                return false;
            }
            catch
            {
                return false;
            }
            finally { con.Close(); }
        }

        #endregion
    }
}
