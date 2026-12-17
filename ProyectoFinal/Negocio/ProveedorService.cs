using ProyectoFinal.DAO;
using ProyectoFinal.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinal.Negocio
{
    internal class ProveedorService
    {

        ProveedorDAO proveedorDAO = new ProveedorDAO();

        //REGISTRAR PROVEEDOR

        public string agregarProveedor(ProveedorDTO proveedor)
        {
            if (string.IsNullOrWhiteSpace(proveedor.NombreEmpresa))
            {
                return "Debe ingresar el nombre de la empresa";
            }

            ProveedorDTO proveedorExistente =
                proveedorDAO.buscarProveedor(proveedor.NombreEmpresa);

            if (proveedorExistente != null)
            {
                return "Ya existe un proveedor con ese nombre";
            }

            return proveedorDAO.agregarProveedor(proveedor);
        }


        //CONSULTAR TODOS LOS PROVEEDORES

        public List<ProveedorDTO> consultarProveedores()
        {
            return proveedorDAO.consultarProveedores();
        }


        //BUSCAR PROVEEDOR

        public ProveedorDTO buscarProveedor(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                return null;
            }

            return proveedorDAO.buscarProveedor(nombre);
        }


        //MODIFICAR PROVEEDOR

        public string modificarProveedor(ProveedorDTO proveedor)
        {
            if (proveedor.IdProveedor <= 0)
            {
                return "Debe seleccionar un proveedor";
            }

            if (string.IsNullOrWhiteSpace(proveedor.NombreEmpresa))
            {
                return "Debe ingresar el nombre de la empresa";
            }

            ProveedorDTO proveedorExistente =
                proveedorDAO.buscarProveedor(proveedor.NombreEmpresa);

            if (proveedorExistente != null &&
                proveedorExistente.IdProveedor != proveedor.IdProveedor)
            {
                return "Ya existe otro proveedor con ese nombre";
            }

            return proveedorDAO.modificarProveedor(proveedor);
        }


        //DESACTIVAR PROVEEDOR

        public string desactivarProveedor(int id)
        {
            if (id <= 0)
            {
                return "Debe seleccionar un proveedor";
            }

            return proveedorDAO.desactivarProveedor(id);
        }

    }
}
