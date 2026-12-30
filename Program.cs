using System;
using System.Data;
using System.Globalization;
using System.Linq.Expressions;
using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic;
using Microsoft.Extensions.Configuration;

namespace CRUD
{
    internal class Program
    {

        static void Main(string[] args)
        {

            IConfiguration configuration = new ConfigurationBuilder()
                .AddUserSecrets<Program>()
                .Build();
            string conn = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection' en los secretos del usuario.");
            Console.WriteLine("=========== Bienvenido al cliente de inventario, que desea hacer ? ==================");
            Console.WriteLine("Presione 1. para insertar un producto");
            Console.WriteLine("Presione 2. para eliminar un producto");
            Console.WriteLine("Presione 3. para editar un producto");
            Console.WriteLine("Presione 4. para ver el inventario");
            
            int opcion;
            while (true)
            {
                Console.Write("Seleccione una opción: ");
                if (int.TryParse(Console.ReadLine(), out opcion))
                {
                    break;
                }

                Console.WriteLine("Error: ingrese un número válido.");
            }

            switch (opcion)
            {
                case 1:
                    Console.WriteLine(" ============== Ingrese los productos que le gustaria agregar a la base de datos ===================");

                    Console.WriteLine(" ============= Ingrese el nombre del producto ===================");
                    string nombre = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(nombre))
                    {
                        Console.WriteLine("Ingrese un nombre valido");
                        return;
                    }

                    Console.WriteLine("Precio del producto: ");
                    var precio = Console.ReadLine();
                    if (!decimal.TryParse(precio, out decimal precioFinal))
                    {
                        Console.WriteLine("Ingrese un decimal valido");
                        return;
                    }

                    Console.WriteLine("Stock del producto: ");
                    var stock = Console.ReadLine();
                    if (!int.TryParse(stock, out int stockFinal))
                    {
                        Console.WriteLine("Ingrese un numero de stock valido");
                        return;
                    }

                    Console.WriteLine("Categoria del producto: ");
                    string categoria = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(categoria))
                    {
                        Console.WriteLine("Ingrese una categoria valida");
                        return;
                    }

                    Console.WriteLine("Fecha de ingreso del producto, formato(YYYY-MM-DD): ");
                    string fechaTexto = Console.ReadLine();

                    if (!DateTime.TryParseExact(fechaTexto, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fechaIngreso))
                    {
                        Console.WriteLine("Fecha inválida. Use el formato YYYY-MM-DD, por ejemplo: 2026-08-15");
                        return;
                    }

                    Console.WriteLine("Producto ingresado:");
                    Console.WriteLine(nombre);
                    Console.WriteLine(precioFinal);
                    Console.WriteLine(stockFinal);
                    Console.WriteLine(categoria);
                    Console.WriteLine(fechaIngreso.ToString("yyyy-MM-dd"));

                    try
                    {
                        using (SqlConnection con = new SqlConnection(conn))
                        {
                            con.Open();
                            using (SqlCommand cmd = new SqlCommand(@"INSERT INTO Productos (Nombre, Precio, Stock, Categoria, FechaIngreso)
                                        VALUES (@Nombre, @Precio, @Stock, @Categoria, @FechaIngreso)", con))
                            {
                                cmd.Parameters.AddWithValue("@Nombre", nombre);
                                cmd.Parameters.AddWithValue("@Precio", precioFinal);
                                cmd.Parameters.AddWithValue("@Stock", stockFinal);
                                cmd.Parameters.AddWithValue("@Categoria", categoria);
                                cmd.Parameters.AddWithValue("@FechaIngreso", fechaIngreso);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;

                case 2:
                    Console.WriteLine("======= ¿Que producto desea eliminar? =============");

                    try
                    {
                        using (SqlConnection con = new SqlConnection(conn))
                        {
                            con.Open();
                            string selectQuery = "SELECT Id, Nombre, Precio, Stock, Categoria, FechaIngreso FROM Productos";
                            using (SqlCommand selectCmd = new SqlCommand(selectQuery, con))
                            using (SqlDataReader reader = selectCmd.ExecuteReader())
                            {
                                Console.WriteLine("Productos disponibles:");

                                if (!reader.HasRows)
                                {
                                    Console.WriteLine("No hay productos registrados.");
                                    return;
                                }

                                while (reader.Read())
                                {
                                    Console.WriteLine($"Id: {reader["Id"]} | Nombre: {reader["Nombre"]} | Precio: {reader["Precio"]} | Stock: {reader["Stock"]}");
                                }
                            }

                            int id;
                            while (true)
                            {
                                Console.Write("Ingrese el Id del producto a eliminar: ");
                                if (int.TryParse(Console.ReadLine(), out id))
                                {
                                    break;
                                }

                                Console.WriteLine("Ingrese un Id válido.");
                            }

                            string deleteQuery = "DELETE FROM Productos WHERE Id = @Id";
                            using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, con))
                            {
                                deleteCmd.Parameters.AddWithValue("@Id", id);
                                int filasAfectadas = deleteCmd.ExecuteNonQuery();

                                if (filasAfectadas > 0)
                                {
                                    Console.WriteLine($"Producto con Id {id} eliminado correctamente.");
                                }
                                else
                                {
                                    Console.WriteLine($"No se encontró un producto con Id {id}.");
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                    break;

                case 3:
                    Console.WriteLine("======= ¿Qué producto desea editar? =============");

                    try
                    {
                        using (SqlConnection con = new SqlConnection(conn))
                        {
                            con.Open();
                            string selectQuery = "SELECT Id, Nombre, Precio, Stock, Categoria, FechaIngreso FROM Productos";
                            using (SqlCommand selectCmd = new SqlCommand(selectQuery, con))
                            using (SqlDataReader reader = selectCmd.ExecuteReader())
                            {
                                Console.WriteLine("Productos disponibles:");

                                if (!reader.HasRows)
                                {
                                    Console.WriteLine("No hay productos registrados.");
                                    return;
                                }

                                while (reader.Read())
                                {
                                    Console.WriteLine($"Id: {reader["Id"]} | Nombre: {reader["Nombre"]} | Precio: {reader["Precio"]} | Stock: {reader["Stock"]}");
                                }
                            }

                            int id;
                            while (true)
                            
                            {
                                Console.Write("Ingrese el Id del producto a editar: ");
                                if (int.TryParse(Console.ReadLine(), out id))
                                {
                                    break;
                                }

                                Console.WriteLine("Ingrese un Id válido.");
                            }

                            Console.Write("Nuevo nombre: ");
                            string nuevoNombre = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(nuevoNombre))
                            {
                                Console.WriteLine("Ingrese un nombre válido.");
                                return;
                            }

                            Console.Write("Nuevo precio: ");
                            var nuevoPrecioTexto = Console.ReadLine();
                            if (!decimal.TryParse(nuevoPrecioTexto, out decimal nuevoPrecio))
                            {
                                Console.WriteLine("Ingrese un precio válido.");
                                return;
                            }

                            Console.Write("Nuevo stock: ");
                            var nuevoStockTexto = Console.ReadLine();
                            if (!int.TryParse(nuevoStockTexto, out int nuevoStock))
                            {
                                Console.WriteLine("Ingrese un stock válido.");
                                return;
                            }

                            Console.Write("Nueva categoría: ");
                            string nuevaCategoria = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(nuevaCategoria))
                            {
                                Console.WriteLine("Ingrese una categoría válida.");
                                return;
                            }

                            string updateQuery = @"UPDATE Productos
                                                  SET Nombre = @Nombre,
                                                      Precio = @Precio,
                                                      Stock = @Stock,
                                                      Categoria = @Categoria
                                                  WHERE Id = @Id";

                            using (SqlCommand updateCmd = new SqlCommand(updateQuery, con))
                            {
                                updateCmd.Parameters.AddWithValue("@Nombre", nuevoNombre);
                                updateCmd.Parameters.AddWithValue("@Precio", nuevoPrecio);
                                updateCmd.Parameters.AddWithValue("@Stock", nuevoStock);
                                updateCmd.Parameters.AddWithValue("@Categoria", nuevaCategoria);
                                updateCmd.Parameters.AddWithValue("@Id", id);

                                int filasAfectadas = updateCmd.ExecuteNonQuery();
                                if (filasAfectadas > 0)
                                {
                                    Console.WriteLine($"Producto con Id {id} actualizado correctamente.");
                                }
                                else
                                {
                                    Console.WriteLine($"No se encontró un producto con Id {id}.");
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                    break;

                case 4:
                    Console.WriteLine("======= Inventario actual =============");

                    try
                    {
                        using (SqlConnection con = new SqlConnection(conn))
                        {
                            con.Open();
                            string selectQuery = "SELECT Id, Nombre, Precio, Stock, Categoria, FechaIngreso FROM Productos";
                            using (SqlCommand selectCmd = new SqlCommand(selectQuery, con))
                            using (SqlDataReader reader = selectCmd.ExecuteReader())
                            {
                                if (!reader.HasRows)
                                {
                                    Console.WriteLine("No hay productos registrados.");
                                    return;
                                }

                                Console.WriteLine("Id | Nombre | Precio | Stock | Categoria | FechaIngreso");
                                while (reader.Read())
                                {
                                    Console.WriteLine($"{reader["Id"]} | {reader["Nombre"]} | {reader["Precio"]} | {reader["Stock"]} | {reader["Categoria"]} | {reader["FechaIngreso"]}");
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                    break;

                default:
                    Console.WriteLine("Error: opción no valida");
                    break;
            }
        }
    }
}

