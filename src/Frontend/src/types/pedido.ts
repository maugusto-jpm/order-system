export default interface Pedido {
  cliente: string;
  produto: string;
  valor: number;
  status: "Pendente" | "Processando" | "Finalizado";
}
