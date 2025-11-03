using L2_BE;
using L5_DAO;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace L4_ORM
{
    public static class ProductoMA
    {
        static DAO dao = new DAO();

        public static void AltaProducto(ProductoBE pProducto)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@Codigo", pProducto.Codigo),
                new SqlParameter("@Nombre", pProducto.Nombre),
                new SqlParameter("@Categoria", pProducto.Categoria.ID),
                new SqlParameter("@Descripcion", pProducto.Descripcion),
                new SqlParameter("@Precio", pProducto.Precio),
            };

            string nonQuery = $"INSERT INTO Producto (Codigo, Nombre, CategoriaID, Descripcion, Existencias, Activo, Precio) " +
                              $"VALUES (@Codigo, @Nombre, @Categoria, @Descripcion, 0, 1, @Precio)";

            dao.EjecutarNonQuery(nonQuery, parametros);
        }

        public static void BajaProducto(ProductoBE pProducto)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@ID", pProducto.ID),
            };

            string nonQuery = $"UPDATE Producto SET Activo = 0 " +
                              $"WHERE ID = @ID";

            dao.EjecutarNonQuery(nonQuery, parametros);

        }

        public static void ModificarProducto(ProductoBE pProducto)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@ID", pProducto.ID),
                new SqlParameter("@Codigo", pProducto.Codigo),
                new SqlParameter("@Nombre", pProducto.Nombre),
                new SqlParameter("@Categoria", pProducto.Categoria.ID),
                new SqlParameter("@Descripcion", pProducto.Descripcion),
                new SqlParameter("@Precio", pProducto.Precio),
            };

            string nonQuery = $"UPDATE Producto SET " +
                              $"Codigo = @Codigo, " +
                              $"Nombre = @Nombre, " +
                              $"CategoriaID = @Categoria, " +
                              $"Descripcion = @Descripcion, " +
                              $"Precio = @Precio " +
                              $"WHERE ID = @ID";

            dao.EjecutarNonQuery(nonQuery, parametros);
        }

        public static void ModificarExistencias(ProductoBE pProducto, int pSub)
        { 
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@ID", pProducto.ID),
                new SqlParameter("@Sub", pSub),
            };

            string nonQuery = $"UPDATE Producto SET Existencias = Existencias - @Sub " +
                              $"WHERE ID = @ID";

            dao.EjecutarNonQuery(nonQuery, parametros);
        }


        public static List<ProductoBE> ConsultarProductos()
        {
            string query = $"SELECT * FROM Producto";

            List<ProductoBE> listaReturn = new List<ProductoBE>();
            List<CategoriaBE> categorias = ConsultarCategorias();

            foreach (object[] producto in dao.EjecutarQuery(query))
            {
                CategoriaBE cat = categorias.Find(x => x.ID == Convert.ToInt32(producto[3]));
                listaReturn.Add(new ProductoBE(producto, cat));
            }
            return listaReturn;
        }

        public static void AltaCategoria(CategoriaBE pCat)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@Nombre", pCat.Nombre),
            };

            string nonQuery = $"INSERT INTO CategoriaProducto (Nombre,  Activa) " +
                              $"VALUES ( @Nombre,  1)";

            dao.EjecutarNonQuery(nonQuery, parametros);
        }

        public static void BajaCategoria(CategoriaBE pCat)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@ID", pCat.ID),
            };

            string nonQuery = $"UPDATE CategoriaProducto SET Activa = 0 " +
                              $"WHERE ID = @ID";

            dao.EjecutarNonQuery(nonQuery, parametros);
        }

        public static void ModificarCategoria(CategoriaBE pCat)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@Nombre", pCat.Nombre),
                new SqlParameter("@ID", pCat.ID),
            };

            string nonQuery = $"UPDATE CategoriaProducto SET Nombre = @Nombre " +
                              $"WHERE ID = @ID";

            dao.EjecutarNonQuery(nonQuery, parametros);

        }

        public static List<CategoriaBE> ConsultarCategorias()
        {

            string query = $"SELECT * FROM CategoriaProducto";

            List<CategoriaBE> listaReturn = new List<CategoriaBE>();

            foreach (object[] categoria in dao.EjecutarQuery(query))
            {
                listaReturn.Add(new CategoriaBE(categoria));
            }
            return listaReturn;
        }
    }
}
