import { useEffect, useState } from "react";
import type Pedido from "../types/pedido";
import OrdersService from "../services/PedidoService";
import OrderForm from "../components/OrderForm";
import Layout from "../components/Layout";

export default function OrdersPage() {
  const [pedidos, setPedidos] = useState<Pedido[]>([]);
  const [carregando, setCarregando] = useState(true);
  const [showForm, setShowForm] = useState(false);

  const carregarPedidos = async () => {
    setCarregando(true);
    try {
      const data = await OrdersService.listar();
      setPedidos(data);
    } catch (err) {
      console.error(err);
    } finally {
      setCarregando(false);
    }
  };

  useEffect(() => {
    carregarPedidos();
  }, []);

  const handleCreated = (novo: Pedido) => {
    setPedidos((prev) => [novo, ...prev]);
    setShowForm(false);
  };

  const totalPedidos = pedidos.length;

  return (
    <Layout title="Gestão de Pedidos" onNewOrder={() => setShowForm(true)}>

      {showForm && (
        <div className="modal show d-block" style={{ backgroundColor: 'rgba(0,0,0,0.5)' }}>
          <div className="modal-dialog">
            <div className="modal-content">
              <div className="modal-header">
                <h5 className="modal-title">Novo Pedido</h5>
                <button
                  type="button"
                  className="btn-close"
                  onClick={() => setShowForm(false)}
                ></button>
              </div>
              <div className="modal-body">
                <OrderForm onCreated={handleCreated} />
              </div>
            </div>
          </div>
        </div>
      )}

      <div className="card">
        <div className="card-header d-flex justify-content-between align-items-center">
          <h5 className="mb-0">Lista de Pedidos</h5>
          <span className="badge bg-primary">{totalPedidos} pedidos</span>
        </div>
        <div className="card-body">
          {carregando ? (
            <div className="text-center py-4">
              <div className="spinner-border text-primary" role="status">
                <span className="visually-hidden">Carregando...</span>
              </div>
            </div>
          ) : pedidos.length === 0 ? (
            <div className="text-center py-4 text-muted">
              <i className="bi bi-inbox fs-1 d-block mb-2"></i>
              <p>Nenhum pedido ainda.</p>
            </div>
          ) : (
            <div className="table-responsive">
              <table className="table table-hover">
                <thead>
                  <tr>
                    <th>Cliente</th>
                    <th>Produto</th>
                    <th>Valor</th>
                    <th>Status</th>
                    <th>Data</th>
                  </tr>
                </thead>
                <tbody>
                  {pedidos.map((pedido, index) => (
                    <tr key={index}>
                      <td>
                        <div className="d-flex align-items-center">
                          <strong>{pedido.cliente}</strong>
                        </div>
                      </td>
                      <td>{pedido.produto}</td>
                      <td className="text-success fw-bold">R$ {pedido.valor.toFixed(2)}</td>
                      <td>
                        <span className={`badge bg-${pedido.status === 'Pendente' ? 'warning' : 'success'}`}>
                          {pedido.status}
                        </span>
                      </td>
                      <td className="text-muted">
                        {new Date(String(pedido.dataCriacao)).toLocaleString('pt-BR')}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>
      </div>
    </Layout>
  );
}
