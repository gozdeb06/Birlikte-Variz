using System.Data.SqlClient;

namespace BirlikteVariz
{
    internal class SqlBaglanti
    {
        public SqlConnection Baglanti()
        {
            SqlConnection baglan = new SqlConnection(
                "Data Source=localhost;Initial Catalog=Birlikte Varız;Integrated Security=True");

            return baglan;
        }
    }
}