using ProyectoFinal.DAO;
using ProyectoFinal.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinal.Negocio
{
    internal class CategoriaService
    {
        CategoriaDAO categoriaDAO = new CategoriaDAO();

        //REGISTRAR CATEGORIA

        public string agregarCategoria(CategoriaDTO categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria.NombreCategoria))
            {
                return "Debe ingresar el nombre de la categoria";
            }

            CategoriaDTO categoriaExistente =
                categoriaDAO.buscarCategoria(categoria.NombreCategoria);

            if (categoriaExistente != null)
            {
                return "Ya existe una categoria con ese nombre";
            }

            return categoriaDAO.agregarCategoria(categoria);
        }


        //CONSULTAR TODAS LAS CATEGORIAS

        public List<CategoriaDTO> consultarCategorias()
        {
            return categoriaDAO.consultarCategorias();
        }


        //BUSCAR CATEGORIA

        public CategoriaDTO buscarCategoria(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                return null;
            }

            return categoriaDAO.buscarCategoria(nombre);
        }


        //MODIFICAR CATEGORIA

        public string modificarCategoria(CategoriaDTO categoria)
        {
            if (categoria.IdCategoria <= 0)
            {
                return "Debe seleccionar una categoria";
            }

            if (string.IsNullOrWhiteSpace(categoria.NombreCategoria))
            {
                return "Debe ingresar el nombre de la categoria";
            }

            CategoriaDTO categoriaExistente =
                categoriaDAO.buscarCategoria(categoria.NombreCategoria);

            if (categoriaExistente != null &&
                categoriaExistente.IdCategoria != categoria.IdCategoria)
            {
                return "Ya existe otra categoria con ese nombre";
            }

            return categoriaDAO.modificarCategoria(categoria);
        }


        //DESACTIVAR CATEGORIA

        public string desactivarCategoria(int id)
        {
            if (id <= 0)
            {
                return "Debe seleccionar una categoria";
            }

            return categoriaDAO.desactivarCategoria(id);
        }

    }
}
