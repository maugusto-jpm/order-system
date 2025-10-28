import { useEffect, useState } from "react";
import type Pedido from "../types/pedido";
import OrdersService from "../services/PedidoService";
import OrderForm from "../components/OrderForm";

export default function OrdersPage() {
  const [pedidos, setPedidos] = useState<Pedido[]>([]);
  const [carregando, setCarregando] = useState(true);

  const carregarPedidos = async () => {
    setCarregando(true);
    try {
      const data = await OrdersService.listar();
      setPedidos(data);
      console.log(data);
    } catch (err) {
      console.error(err);
    } finally {
      setCarregando(false);
    }
  };

  useEffect(() => {
    carregarPedidos();
    console.log(pedidos);
  }, []);

  const handleCreated = (novo: Pedido) => {
    setPedidos((prev) => [novo, ...prev]);
    console.log(pedidos);
  };

  return (
    <div className="max-w-2xl mx-auto p-6">
      <h1 className="text-3xl font-bold mb-4">Gestão de Pedidos</h1>

      <OrderForm onCreated={handleCreated} />

      <h2 className="text-xl font-semibold mb-2">Lista de Pedidos</h2>

      {carregando ? (
        <p className="text-gray-500">Carregando...</p>
      ) : pedidos.length === 0 ? (
        <p className="text-gray-500">Nenhum pedido ainda.</p>
      ) : (
        <ul className="space-y-2">
          {pedidos.map((pedido, index) => (
            <li
              key={index}
              className="border rounded-lg p-3 shadow-sm bg-white flex justify-between"
            >
              <div>
                <strong>{pedido.cliente}</strong> — {pedido.produto}
              </div>
              <div className="text-sm text-gray-600">
                {pedido.status} • R$ {pedido.valor.toFixed(2)}
              </div>
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}
