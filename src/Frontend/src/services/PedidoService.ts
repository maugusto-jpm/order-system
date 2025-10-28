import ApiService from "./ApiService";
import type Pedido from "../types/pedido";

const OrderService = {
  async listar(): Promise<Pedido[]> {
    const axiosResponse = await ApiService.get<Pedido[]>("/orders");

    console.log(axiosResponse);

    return axiosResponse.data;
  },

  async obter(id: number): Promise<Pedido> {
    const { data } = await ApiService.get<Pedido>(`/orders/${id}`);

    return data;
  },

  async criar(pedido: Omit<Pedido, "id" | "status" | "dataCriacao">): Promise<Pedido> {
    const { data } = await ApiService.post<Pedido>("/orders", pedido);

    return data;
  },
};

export default OrderService;
