import React, { useEffect, useState } from "react";
import axios from "axios";

const estados = [
  { id: 1, descripcion: "HABILITADA" },
  { id: 2, descripcion: "BLOQUEADA" },
  { id: 3, descripcion: "VENCIDA" },
  { id: 4, descripcion: "ROBADA" },
  { id: 5, descripcion: "DENUNCIADA" },
];

const CardManager = () => {
  const [clientes, setClientes] = useState([]);
  const [editandoId, setEditandoId] = useState(null);
  const [nuevoEstado, setNuevoEstado] = useState("");

  useEffect(() => {
    axios.get("https://localhost:7160/api/cards")
      .then(res => setClientes(res.data))
      .catch(err => console.error("Error cargando clientes:", err));
  }, []);

  const handleEditar = (id, estadoActual) => {
    setEditandoId(id);
    setNuevoEstado(estadoActual);
  };

  const handleGuardar = async (id) => {
    try {
      await axios.put(`https://localhost:7160/api/cards/${id}/state`, {
        newStateId: parseInt(nuevoEstado, 10)
      });

      // actualizar en memoria sin recargar toda la lista
      setClientes(clientes.map(c =>
        c.idTarjeta === id ? { ...c, idEstadoActual: nuevoEstado } : c
      ));

      setEditandoId(null);
    } catch (error) {
      console.error("Error al actualizar estado:", error);
    }
  };

  return (
    <div className="p-4">
      <h2 className="text-xl font-bold mb-4">Listado de Clientes</h2>
      <table className="table-auto border-collapse border border-gray-400 w-full">
        <thead>
          <tr className="bg-gray-200">
            <th className="border p-2">ID Tarjeta</th>
            <th className="border p-2">Cliente</th>
            <th className="border p-2">N tarjeta</th>
            <th className="border p-2">Estado</th>
            <th className="border p-2">Acciones</th>
          </tr>
        </thead>
        <tbody>
          {clientes.map(c => (
            <tr key={c.idTarjeta}>
              <td className="border p-2">{c.idTarjeta}</td>
              <td className="border p-2">{c.nombreCliente}</td>
              <td className="border p-2">{c.numeroTarjeta}</td>
              <td className="border p-2">
                  {editandoId === c.idTarjeta ? (
                    <select
                      value={nuevoEstado}
                      onChange={(e) => setNuevoEstado(parseInt(e.target.value))}
                      className="border p-1"
                    >
                      {estados.map(e => (
                        <option key={e.id} value={e.id}>
                          {e.descripcion}
                        </option>
                      ))}
                    </select>
                  ) : (
                    c.estadoNombre   // 👈 ahora siempre muestra el estado al cargar
                  )}
                </td>
              <td className="border p-2">
                {editandoId === c.idTarjeta ? (
                  <>
                    <button
                      onClick={() => handleGuardar(c.idTarjeta)}
                      className="bg-green-500 text-white px-2 py-1 rounded mr-2"
                    >
                      Guardar
                    </button>
                    <button
                      onClick={() => setEditandoId(null)}
                      className="bg-gray-400 text-white px-2 py-1 rounded"
                    >
                      Cancelar
                    </button>
                  </>
                ) : (
                  <button
                    onClick={() => handleEditar(c.idTarjeta, c.idEstadoActual)}
                    className="bg-blue-500 text-white px-2 py-1 rounded"
                  >
                    Editar
                  </button>
                )}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
};

export default CardManager;