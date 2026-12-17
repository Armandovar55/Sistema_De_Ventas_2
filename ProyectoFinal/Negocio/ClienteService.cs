using ProyectoFinal.DAO;
using ProyectoFinal.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinal.Negocio
{
    internal class ClienteService
    {

        ClienteDAO clienteDAO = new ClienteDAO();

        //REGISTRAR CLIENTE

        public string agregarCliente(ClienteDTO cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.Identificacion))
            {
                return "Debe ingresar la identificacion";
            }

            if (string.IsNullOrWhiteSpace(cliente.NombreCompleto))
            {
                return "Debe ingresar el nombre completo";
            }

            ClienteDTO clienteExistente =
                clienteDAO.buscarCliente(cliente.Identificacion);

            if (clienteExistente != null)
            {
                return "Ya existe un cliente con esa identificacion";
            }

            return clienteDAO.agregarCliente(cliente);
        }


        //CONSULTAR TODOS LOS CLIENTES

        public List<ClienteDTO> consultarClientes()
        {
            return clienteDAO.consultarClientes();
        }


        //BUSCAR CLIENTE

        public ClienteDTO buscarCliente(string identificacion)
        {
            if (string.IsNullOrWhiteSpace(identificacion))
            {
                return null;
            }

            return clienteDAO.buscarCliente(identificacion);
        }


        //MODIFICAR CLIENTE

        public string modificarCliente(ClienteDTO cliente)
        {
            if (cliente.IdCliente <= 0)
            {
                return "Debe seleccionar un cliente";
            }

            if (string.IsNullOrWhiteSpace(cliente.Identificacion))
            {
                return "Debe ingresar la identificacion";
            }

            if (string.IsNullOrWhiteSpace(cliente.NombreCompleto))
            {
                return "Debe ingresar el nombre completo";
            }

            ClienteDTO clienteExistente =
                clienteDAO.buscarCliente(cliente.Identificacion);

            if (clienteExistente != null &&
                clienteExistente.IdCliente != cliente.IdCliente)
            {
                return "La identificacion pertenece a otro cliente";
            }

            return clienteDAO.modificarCliente(cliente);
        }


        //DESACTIVAR CLIENTE

        public string desactivarCliente(int id)
        {
            if (id <= 0)
            {
                return "Debe seleccionar un cliente";
            }

            return clienteDAO.desactivarCliente(id);
        }
    }
}
