export default interface Pedido {
  id: String;
  cliente: string;
  produto: string;
  valor: number;
  status: "Pendente" | "Processando" | "Finalizado";
  dataCriacao: String;
}
