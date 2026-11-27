DROP DATABASE IF EXISTS ecommerce_livros;

CREATE DATABASE ecommerce_livros
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE ecommerce_livros;

-- =========================================================
-- 1. TABELAS DE DOMÍNIO / APOIO (ValueGeneratedNever)
-- =========================================================

CREATE TABLE paises (
    id INT NOT NULL,
    nome VARCHAR(60) NOT NULL,
    PRIMARY KEY (id)
) ENGINE=InnoDB;

CREATE TABLE estados (
    id INT NOT NULL,
    nome VARCHAR(60) NOT NULL,
    uf VARCHAR(2) NOT NULL,
    pais_id INT NOT NULL,
    PRIMARY KEY (id),
    CONSTRAINT fk_estados_pais FOREIGN KEY (pais_id) REFERENCES paises (id) ON DELETE RESTRICT
) ENGINE=InnoDB;

CREATE TABLE tipos_logradouro (
    id INT NOT NULL,
    nome VARCHAR(40) NOT NULL,
    PRIMARY KEY (id)
) ENGINE=InnoDB;

CREATE TABLE tipos_telefone (
    id INT NOT NULL,
    nome VARCHAR(40) NOT NULL,
    PRIMARY KEY (id)
) ENGINE=InnoDB;

CREATE TABLE categorias (
    id INT NOT NULL,
    nome VARCHAR(60) NOT NULL,
    tipo INT NOT NULL COMMENT '1 = Inativacao, 2 = Ativacao',
    PRIMARY KEY (id)
) ENGINE=InnoDB;

-- =========================================================
-- 2. ENTIDADES DE RUNTIME E AUDITORIA
-- =========================================================

CREATE TABLE usuarios (
    id INT NOT NULL AUTO_INCREMENT,
    dt_cadastro DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    nome VARCHAR(100) NOT NULL,
    email VARCHAR(100) NOT NULL,
    perfil VARCHAR(50) NOT NULL,
    permissoes VARCHAR(500) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY uk_usuarios_email (email)
) ENGINE=InnoDB;

CREATE TABLE fornecedores (
    id INT NOT NULL AUTO_INCREMENT,
    dt_cadastro DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    razao_social VARCHAR(100) NOT NULL,
    nome_fantasia VARCHAR(60) NOT NULL,
    cnpj VARCHAR(14) NOT NULL,
    email VARCHAR(100) NOT NULL,
    status_atual INT NOT NULL COMMENT '1 = Ativo, 2 = Inativo',
    tipo_logradouro_id INT NOT NULL,
    logradouro VARCHAR(100) NOT NULL,
    numero VARCHAR(10) NOT NULL,
    complemento VARCHAR(60) NULL,
    bairro VARCHAR(60) NOT NULL,
    cep VARCHAR(8) NOT NULL,
    cidade VARCHAR(60) NOT NULL,
    estado_id INT NOT NULL,
    pais_id INT NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY uk_fornecedores_cnpj (cnpj),
    INDEX idx_fornecedores_cidade (cidade),
    INDEX idx_fornecedores_estado_id (estado_id),
    INDEX idx_fornecedores_status_atual (status_atual),
    CONSTRAINT fk_fornecedores_tipo_logradouro FOREIGN KEY (tipo_logradouro_id) REFERENCES tipos_logradouro (id) ON DELETE RESTRICT,
    CONSTRAINT fk_fornecedores_estado FOREIGN KEY (estado_id) REFERENCES estados (id) ON DELETE RESTRICT,
    CONSTRAINT fk_fornecedores_pais FOREIGN KEY (pais_id) REFERENCES paises (id) ON DELETE RESTRICT
) ENGINE=InnoDB;

CREATE TABLE fornecedor_telefones (
    id INT NOT NULL AUTO_INCREMENT,
    fornecedor_id INT NOT NULL,
    tipo_telefone_id INT NOT NULL,
    ddd VARCHAR(2) NOT NULL,
    numero VARCHAR(9) NOT NULL,
    PRIMARY KEY (id),
    CONSTRAINT fk_fornecedor_telefones_fornecedor FOREIGN KEY (fornecedor_id) REFERENCES fornecedores (id) ON DELETE CASCADE,
    CONSTRAINT fk_fornecedor_telefones_tipo FOREIGN KEY (tipo_telefone_id) REFERENCES tipos_telefone (id) ON DELETE RESTRICT
) ENGINE=InnoDB;

CREATE TABLE historicos_status (
    id INT NOT NULL AUTO_INCREMENT,
    dt_cadastro DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    fornecedor_id INT NOT NULL,
    tipo_evento INT NOT NULL COMMENT '1 = Inativacao, 2 = Ativacao',
    categoria_id INT NOT NULL,
    justificativa VARCHAR(255) NOT NULL,
    usuario_id INT NOT NULL,
    PRIMARY KEY (id),
    CONSTRAINT fk_historicos_status_fornecedor FOREIGN KEY (fornecedor_id) REFERENCES fornecedores (id) ON DELETE CASCADE,
    CONSTRAINT fk_historicos_status_categoria FOREIGN KEY (categoria_id) REFERENCES categorias (id) ON DELETE RESTRICT,
    CONSTRAINT fk_historicos_status_usuario FOREIGN KEY (usuario_id) REFERENCES usuarios (id) ON DELETE RESTRICT
) ENGINE=InnoDB;

CREATE TABLE auditorias (
    id INT NOT NULL AUTO_INCREMENT,
    dt_cadastro DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    nome_tabela VARCHAR(60) NOT NULL,
    registro_id INT NOT NULL,
    dados_alterados LONGTEXT NOT NULL,
    usuario_id INT NOT NULL,
    PRIMARY KEY (id),
    INDEX idx_auditorias_nome_tabela_registro_id (nome_tabela, registro_id),
    CONSTRAINT fk_auditorias_usuario FOREIGN KEY (usuario_id) REFERENCES usuarios (id) ON DELETE RESTRICT
) ENGINE=InnoDB;

-- =========================================================
-- 3. CARGA INICIAL (DOMÍNIOS, USUÁRIOS E FORNECEDORES)
-- =========================================================

INSERT INTO paises (id, nome) VALUES
(1, 'Brasil');

INSERT INTO estados (id, nome, uf, pais_id) VALUES
(1, 'Acre', 'AC', 1),
(2, 'Alagoas', 'AL', 1),
(3, 'Amapá', 'AP', 1),
(4, 'Amazonas', 'AM', 1),
(5, 'Bahia', 'BA', 1),
(6, 'Ceará', 'CE', 1),
(7, 'Distrito Federal', 'DF', 1),
(8, 'Espírito Santo', 'ES', 1),
(9, 'Goiás', 'GO', 1),
(10, 'Maranhão', 'MA', 1),
(11, 'Mato Grosso', 'MT', 1),
(12, 'Mato Grosso do Sul', 'MS', 1),
(13, 'Minas Gerais', 'MG', 1),
(14, 'Pará', 'PA', 1),
(15, 'Paraíba', 'PB', 1),
(16, 'Paraná', 'PR', 1),
(17, 'Pernambuco', 'PE', 1),
(18, 'Piauí', 'PI', 1),
(19, 'Rio de Janeiro', 'RJ', 1),
(20, 'Rio Grande do Norte', 'RN', 1),
(21, 'Rio Grande do Sul', 'RS', 1),
(22, 'Rondônia', 'RO', 1),
(23, 'Roraima', 'RR', 1),
(24, 'Santa Catarina', 'SC', 1),
(25, 'São Paulo', 'SP', 1),
(26, 'Sergipe', 'SE', 1),
(27, 'Tocantins', 'TO', 1);

INSERT INTO tipos_logradouro (id, nome) VALUES
(1, 'Rua'),
(2, 'Avenida'),
(3, 'Alameda'),
(4, 'Travessa'),
(5, 'Praça'),
(6, 'Rodovia'),
(7, 'Estrada');

INSERT INTO tipos_telefone (id, nome) VALUES
(1, 'Comercial'),
(2, 'Celular'),
(3, 'WhatsApp'),
(4, 'Fixo'),
(5, 'SAC');

INSERT INTO categorias (id, nome, tipo) VALUES
(1, 'Encerramento de atividades', 1),
(2, 'Descumprimento contratual', 1),
(3, 'Inadimplência / Pendência fiscal', 1),
(4, 'Suspensão temporária a pedido', 1),
(5, 'Regularização cadastral / fiscal', 2),
(6, 'Renovação de contrato', 2),
(7, 'Reativação comercial aprovada', 2);

INSERT INTO usuarios (id, nome, email, perfil, permissoes) VALUES
(1, 'Administrador Sistema', 'admin@ecommercelivros.com.br', 'Administrador', 'FORNECEDOR_INCLUIR,FORNECEDOR_ALTERAR,FORNECEDOR_INATIVAR,FORNECEDOR_ATIVAR,FORNECEDOR_CONSULTAR'),
(2, 'Operador Consulta', 'operador@ecommercelivros.com.br', 'Operador', 'FORNECEDOR_CONSULTAR');

INSERT INTO fornecedores (
    id, razao_social, nome_fantasia, cnpj, email, status_atual,
    tipo_logradouro_id, logradouro, numero, complemento, bairro, cep, cidade, estado_id, pais_id
) VALUES
(1, 'Editora Horizonte Literário Ltda', 'Horizonte Livros', '11222333000181', 'contato@horizontelivros.com.br', 1, 2, 'Paulista', '1578', 'Conjunto 402', 'Bela Vista', '01310200', 'São Paulo', 25, 1),
(2, 'Distribuidora Nacional de Publicações S.A.', 'DNP Livros', '33000167000101', 'comercial@dnplivros.com.br', 1, 1, 'da Quitanda', '86', 'Sala 301', 'Centro', '20091005', 'Rio de Janeiro', 19, 1),
(3, 'Gráfica e Editora Serra Azul Ltda', 'Editora Serra Azul', '45997418000153', 'vendas@editoraserraazul.com.br', 1, 1, 'Voluntários Fernando Pinheiro Franco', '510', NULL, 'Centro', '08710500', 'Mogi das Cruzes', 25, 1),
(4, 'Atacadista Sul-Brasileiro de Livros Técnicos Ltda', 'SulTech Books', '60701190000104', 'atendimento@sultechbooks.com.br', 1, 2, 'Sete de Setembro', '2450', 'Galpão B', 'Rebouças', '80230010', 'Curitiba', 16, 1),
(5, 'Companhia Mineira de Papel e Edições Ltda', 'Edições Gerais', '00000000000191', 'financeiro@edicoesgerais.com.br', 2, 2, 'Afonso Pena', '1200', 'Loja 12', 'Centro', '30130003', 'Belo Horizonte', 13, 1);

INSERT INTO fornecedor_telefones (fornecedor_id, tipo_telefone_id, ddd, numero) VALUES
(1, 1, '11', '32548890'),
(1, 3, '11', '987654321'),
(2, 1, '21', '22334455'),
(2, 5, '21', '22334499'),
(3, 1, '11', '47991122'),
(3, 2, '11', '991234567'),
(4, 1, '41', '33229900'),
(5, 4, '31', '32145566');

INSERT INTO historicos_status (fornecedor_id, tipo_evento, categoria_id, justificativa, usuario_id) VALUES
(5, 1, 3, 'Fornecedor suspenso temporariamente devido a pendências na certidão negativa fiscal.', 1);

INSERT INTO auditorias (nome_tabela, registro_id, dados_alterados, usuario_id) VALUES
('fornecedores', 1, '{"Operacao":"INCLUSAO","RazaoSocial":"Editora Horizonte Literário Ltda","Cnpj":"11222333000181"}', 1),
('fornecedores', 2, '{"Operacao":"INCLUSAO","RazaoSocial":"Distribuidora Nacional de Publicações S.A.","Cnpj":"33000167000101"}', 1),
('fornecedores', 3, '{"Operacao":"INCLUSAO","RazaoSocial":"Gráfica e Editora Serra Azul Ltda","Cnpj":"45997418000153"}', 1),
('fornecedores', 4, '{"Operacao":"INCLUSAO","RazaoSocial":"Atacadista Sul-Brasileiro de Livros Técnicos Ltda","Cnpj":"60701190000104"}', 1),
('fornecedores', 5, '{"Operacao":"INATIVACAO","RazaoSocial":"Companhia Mineira de Papel e Edições Ltda","CategoriaId":3}', 1);

