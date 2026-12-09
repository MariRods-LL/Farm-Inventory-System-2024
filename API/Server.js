
// API QUE CRIA UM SEVIDOR LOCAL
const express = require('express');
const app = express();
const bodyParser = require('body-parser');
const port = 4000; // Porta do servidor 
const cors = require('cors');
app.use(cors());


app.use(express.json());

// Endpoint para processar o pagamento
// Endpoint para GET - só para teste
app.get('/api/payment/confirm', (req, res) => {
    res.send('Este endpoint só aceita requisições POST para processar pagamentos.');
});

app.get('/', (req, res) => {
    res.send('Servidor está ativo e funcionando!');
});
const path = require('path');
app.post('/api/payment/confirm', (req, res) => {
    const { CardName, CardNumber, ExpiryDate, Cvv } = req.body;

    // Simular processamento de pagamento
    if (CardNumber && Cvv) {
        res.json({ message: "Compra realizada com Sucesso", status: "OK" });
        

    } else {
        res.status(400).json({ message: "Erro ao processar o pagamento" });
    }
});

app.use(bodyParser.json());
const sqlite3 = require('sqlite3').verbose();

// Criar ou abrir o banco de dados SQLite
const db = new sqlite3.Database('C:\\Users\\Rodrigues\\OneDrive\\Área de Trabalho\\College\\PIM 4\\SOFTWARE\\C#\\PIM_IV_Trabalho\\DATABASE\\SQLDATABASEPIM.db');

// Criar a tabela se não existir
db.serialize(() => {
    db.run(`
        CREATE TABLE IF NOT EXISTS User (
            ID User INTEGER PRIMARY KEY AUTOINCREMENT,
            Username TEXT NOT NULL,
            Email TEXT NOT NULL UNIQUE,
             Password TEXT NOT NULL,
             Datanasc TEXT NOT NULL
        )
    `);
});

// Rota para cadastrar o usuário
app.post('/api/cadastrar', (req, res) => {
    const { nome, email, senha } = req.body;

    // Inserir os dados no banco de dados
    const stmt = db.prepare('INSERT INTO User (Username, Email, Password) VALUES (?, ?, ?)');
    stmt.run(nome, email, senha, function(err) {
        if (err) {
            res.status(500).json({ success: false, message: 'Erro ao cadastrar o usuário: ' + err.message });
        } else {
            res.json({ success: true, message: 'Usuário cadastrado com sucesso!' });
        }
    });
    stmt.finalize();
});


app.post('/api/Refinar_Senha', (req, res) => {
    const { nome,  senha } = req.body;
   
    const stmt = db.prepare('UPDATE User SET Password = ? WHERE  Username = ?') ;
    stmt.run(senha,nome, function(err) {
        if (err) {
            res.status(500).json({ success: false, message: 'Erro ao alterar a senha: ' + err.message });
        } else {
            res.json({ success: true, message: 'Senha alterada com sucesso!' });
        }
    });
    
    stmt.finalize();
});

app.get('/api/compras', (req, res) => {
    const nome = req.query.nome; // Obtém o nome do cliente a partir da query string

    if (!nome) {
        return res.status(400).json({ error: 'O nome do cliente é necessário' });
    }

    const query = 'SELECT Id_pedido, Nome_Produto, Quantidade, Preco, Preco_total FROM Pedido WHERE Nome_cliente LIKE ?';
    const params = [`%${nome}%`]; // Passando o nome com o curinga '%' para a consulta SQL

    db.all(query, params, (err, rows) => {
        if (err) {
            console.error('Erro ao consultar o banco de dados:', err);
            return res.status(500).json({ error: 'Erro ao consultar o banco de dados' });
        } else {
            // Garantir que os dados sejam retornados com nomes compatíveis
            const compras = rows.map(row => ({
                id: row.Id_pedido,
                nome: row.Nome_Produto,
                valor: row.Preco,
                qta: row.Quantidade,
                valorTotal: row.Preco_total
            }));

            return res.json(compras); // Retorna os dados com nomes de campos compatíveis
        }
    });
});







//iniciar o servidor
app.listen(port, () => {
    console.log(`## SERVIDOR ABERTO ##\nServidor rodando em http://localhost:${port}`);
});