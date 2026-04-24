Cliente cliente = new Cliente("Ana Lima", "123.456.789-00", "São Paulo");
Vendedor vendedor = new Vendedor("Robinson", 5);
Produto produto = new Produto("Notebook", 3500.00, 2);
Pagamento pagamento = new Pagamento("Cartão de Crédito", 3);
Entrega entrega = new Entrega("Rua das Flores, 100", 15, "Expresso");

Pedido pedido = new Pedido(1001, cliente, vendedor, produto, pagamento, entrega);

pedido.ExibirResumo();