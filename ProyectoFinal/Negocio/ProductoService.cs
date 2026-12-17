using ProyectoFinal.DAO;
using ProyectoFinal.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinal.Negocio
{
    internal class ProductoService
    {
        ProductoDAO productoDAO = new ProductoDAO();
        CategoriaDAO categoriaDAO = new CategoriaDAO();

        //VALIDAR PRODUCTO

        private string validarProducto(ProductoDTO producto)
        {
            if (string.IsNullOrWhiteSpace(producto.CodigoProducto))
            {
                return "Debe ingresar el codigo del producto";
            }

            if (string.IsNullOrWhiteSpace(producto.NombreProducto))
            {
                return "Debe ingresar el nombre del producto";
            }

            if (producto.PrecioCompra <= 0)
            {
                return "El precio de compra debe ser mayor que cero";
            }

            if (producto.PrecioVenta <= 0)
            {
                return "El precio de venta debe ser mayor que cero";
            }

            if (producto.StockActual < 0)
            {
                return "El stock actual no puede ser negativo";
            }

            if (producto.StockMinimo < 0)
            {
                return "El stock minimo no puede ser negativo";
            }

            if (producto.IdCategoria <= 0)
            {
                return "Debe seleccionar una categoria";
            }

            List<CategoriaDTO> categorias =
                categoriaDAO.consultarCategorias();

            bool categoriaValida = categorias.Any(
                c => c.IdCategoria == producto.IdCategoria &&
                     c.Estado == true);

            if (categoriaValida == false)
            {
                return "Debe seleccionar una categoria activa";
            }

            return "";
        }


        //REGISTRAR PRODUCTO

        public string agregarProducto(ProductoDTO producto)
        {
            string validacion = validarProducto(producto);

            if (validacion != "")
            {
                return validacion;
            }

            ProductoDTO productoExistente =
                productoDAO.buscarProducto(producto.CodigoProducto);

            if (productoExistente != null)
            {
                return "Ya existe un producto con ese codigo";
            }

            return productoDAO.agregarProducto(producto);
        }


        //CONSULTAR TODOS LOS PRODUCTOS

        public List<ProductoDTO> consultarProductos()
        {
            return productoDAO.consultarProductos();
        }


        //BUSCAR PRODUCTO

        public ProductoDTO buscarProducto(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
            {
                return null;
            }

            return productoDAO.buscarProducto(codigo);
        }


        //MODIFICAR PRODUCTO

        public string modificarProducto(ProductoDTO producto)
        {
            if (producto.IdProducto <= 0)
            {
                return "Debe seleccionar un producto";
            }

            string validacion = validarProducto(producto);

            if (validacion != "")
            {
                return validacion;
            }

            ProductoDTO productoExistente =
                productoDAO.buscarProducto(producto.CodigoProducto);

            if (productoExistente != null &&
                productoExistente.IdProducto != producto.IdProducto)
            {
                return "El codigo pertenece a otro producto";
            }

            return productoDAO.modificarProducto(producto);
        }


        //DESACTIVAR PRODUCTO

        public string desactivarProducto(int id)
        {
            if (id <= 0)
            {
                return "Debe seleccionar un producto";
            }

            return productoDAO.desactivarProducto(id);
        }


        //CONSULTAR PRODUCTOS CON STOCK BAJO

        public List<ProductoDTO> consultarStockBajo()
        {
            List<ProductoDTO> listaProductos =
                productoDAO.consultarProductos();

            List<ProductoDTO> stockBajo = listaProductos
                .Where(p => p.StockActual <= p.StockMinimo &&
                            p.Estado == true)
                .ToList();

            return stockBajo;
        }

    }
}
