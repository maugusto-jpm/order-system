import { useForm } from "react-hook-form";
import OrderService from "../services/PedidoService";
import type Pedido from "../types/pedido";
import { useState } from "react";

type NovoPedido = Omit<Pedido, "id" | "status" | "dataCriacao">;

interface Props {
  onCreated: (pedido: Pedido) => void;
}

export default function OrderForm({ onCreated }: Props) {
  const { register, handleSubmit, reset } = useForm<NovoPedido>();
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const onSubmit = async (data: NovoPedido) => {
    setLoading(true);
    setError(null);
    try {
      const novo = await OrderService.criar(data);
      onCreated(novo);
      reset();
    } catch (err) {
      console.error(err);
      setError("Erro ao criar pedido.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <form
      onSubmit={handleSubmit(onSubmit)}
      className="bg-white shadow-md rounded-lg p-6 mb-6 space-y-4"
    >
      <h2 className="text-xl font-semibold">Novo Pedido</h2>

      <div>
        <label className="block text-sm font-medium mb-1">Cliente</label>
        <input
          {...register("cliente", { required: true })}
          className="border rounded-md p-2 w-full"
          placeholder="Nome do cliente"
        />
      </div>

      <div>
        <label className="block text-sm font-medium mb-1">Produto</label>
        <input
          {...register("produto", { required: true })}
          className="border rounded-md p-2 w-full"
          placeholder="Nome do produto"
        />
      </div>

      <div>
        <label className="block text-sm font-medium mb-1">Valor (R$)</label>
        <input
          type="number"
          step="0.01"
          {...register("valor", { required: true, min: 0 })}
          className="border rounded-md p-2 w-full"
          placeholder="0.00"
        />
      </div>

      {error && <p className="text-red-500 text-sm">{error}</p>}

      <button
        type="submit"
        disabled={loading}
        className="bg-blue-600 text-white px-4 py-2 rounded-md hover:bg-blue-700 disabled:opacity-50"
      >
        {loading ? "Enviando..." : "Criar Pedido"}
      </button>
    </form>
  );
}
