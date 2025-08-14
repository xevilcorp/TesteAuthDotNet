# API de Demonstração - InMemory DB

Esta API é apenas para **teste e demonstração**, usando um **banco de dados em memória**, ou seja, os dados **reiniciam toda vez que a aplicação é reiniciada**.

---

## Endpoints

### 1. Criar Usuário

**POST** `/api/user/create`

Cria um novo usuário.

**Request Body:**

```json
{
  "Name": "Felipe",
  "Email": "felipe@gmail.com",
  "Password": "123456",
  "Roles": ["Admin"]
}
```

**Observações:**

- Pode adicionar múltiplas roles.

---

### 2. Login

**POST** `/api/user/login`

Faz login de um usuário e retorna um **Bearer Token**.

**Request Body:**

```json
{
  "Email": "felipe@gmail.com",
  "Password": "123456"
}
```

**Response:**

```json
{
  "token": "seu-token-aqui"
}
```

---

### 3. Listar Produtos

**GET** `/api/product/list`

Retorna todos os produtos cadastrados.

**Headers:**

```
Authorization: Bearer <token>
```

**Response:**

```json
[
  {
    "id": 1,
    "name": "Arroz"
  }
]
```

**Observações:**

- Qualquer usuário logado pode acessar este endpoint.

---

### 4. Criar Produto

**POST** `/api/product/create`

Cadastra um novo produto.

**Headers:**

```
Authorization: Bearer <token>
```

**Request Body:**

```json
{
  "Name": "Arroz"
}
```

**Observações:**

- Apenas usuários com **role "Admin"** podem criar produtos.
