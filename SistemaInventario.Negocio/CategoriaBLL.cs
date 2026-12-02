using System;
using System.Collections.Generic;
using SistemaInventario.Datos;
using SistemaInventario.Entidades;

namespace SistemaInventario.Negocio
{
    public class CategoriaBLL
    {
        private readonly CategoriaDAL _categoriaDAL = new CategoriaDAL();

        public List<Categoria> ObtenerCategorias()
        {
            return _categoriaDAL.Listar();
        }

        public void GuardarCategoria(Categoria categoria)
        {
            ValidarCategoria(categoria);

            if (_categoriaDAL.ExisteNombre(categoria.Nombre.Trim(), categoria.CategoriaId))
            {
                throw new InvalidOperationException("Ya existe una categoría registrada con ese nombre.");
            }

            categoria.Nombre = categoria.Nombre.Trim();

            if (categoria.CategoriaId == 0)
            {
                if (!_categoriaDAL.Insertar(categoria))
                {
                    throw new Exception("No se pudo registrar la categoría en la base de datos.");
                }
            }
            else
            {
                if (!_categoriaDAL.Actualizar(categoria))
                {
                    throw new Exception("No se pudo actualizar la categoría. Verifique que aún exista.");
                }
            }
        }

        public void EliminarCategoria(int categoriaId)
        {
            if (categoriaId <= 0)
            {
                throw new ArgumentException("Seleccione una categoría válida para eliminar.");
            }

            if (_categoriaDAL.TieneProductosAsociados(categoriaId))
            {
                throw new InvalidOperationException("No se puede eliminar la categoría porque tiene productos asociados.");
            }

            if (!_categoriaDAL.Eliminar(categoriaId))
            {
                throw new Exception("No se pudo eliminar la categoría seleccionada.");
            }
        }

        private void ValidarCategoria(Categoria categoria)
        {
            if (categoria == null)
            {
                throw new ArgumentNullException(nameof(categoria), "Los datos de la categoría son nulos.");
            }

            if (string.IsNullOrWhiteSpace(categoria.Nombre))
            {
                throw new ArgumentException("El nombre de la categoría es obligatorio.");
            }

            if (categoria.Nombre.Trim().Length > 50)
            {
                throw new ArgumentException("El nombre de la categoría no puede superar los 50 caracteres.");
            }
        }
    }
}