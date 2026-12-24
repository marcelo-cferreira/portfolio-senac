-- ====================================================================
-- Banco de dados (MySQL) | UC4 | funções (UDF) e consultas
-- Base usada: loja_teste (TechStore Brasil), do material do professor:
-- https://github.com/haroldocurti/TDS01-UC4/blob/main/Data/loja_teste_completo.sql
-- O resultado esperado de cada teste está no comentário ao lado.
-- ====================================================================
USE loja_teste;


-- --------------------------------------------------------------------
-- 1. fn_situacao_estoque: situação do estoque pela quantidade
--    Exemplo da Aula 02, digitado acompanhando a aula.
-- --------------------------------------------------------------------
DROP FUNCTION IF EXISTS fn_situacao_estoque;
CREATE FUNCTION fn_situacao_estoque(p_qtd INT)
RETURNS VARCHAR(10)
DETERMINISTIC
RETURN CASE
        WHEN p_qtd < 10 THEN "Repor"
        WHEN p_qtd < 20 THEN "Atenção"
        WHEN p_qtd >= 60 THEN "Excesso"
        ELSE "Ok"
    END;

-- quantos produtos em cada situação
SELECT fn_situacao_estoque(estoque) AS situacao,
    COUNT(*) AS produtos
FROM produtos
GROUP BY situacao
ORDER BY produtos DESC;        -- Ok 38 | Atenção 17 | Excesso 7 | Repor 6

-- situação de cada produto
SELECT nome AS "produto",
    fn_situacao_estoque(estoque) AS "Situação"
FROM produtos
LIMIT 5;


-- --------------------------------------------------------------------
-- 2. fn_frete: frete pela UF e pelo valor da compra
--    Aula 02: o professor deu só o esqueleto da função; as regras são minhas.
--    Compra de R$ 300 ou mais: frete grátis.
-- --------------------------------------------------------------------
DROP FUNCTION IF EXISTS fn_frete;
DELIMITER $$
CREATE FUNCTION fn_frete(p_uf CHAR(2), p_valor DECIMAL(10,2))
RETURNS DECIMAL(10,2)
DETERMINISTIC
BEGIN
DECLARE v_frete DECIMAL(10,2);

IF p_valor >= 300 THEN
SET v_frete = 0;
ELSEIF p_uf = 'SP' THEN
SET v_frete = 15;
ELSEIF p_uf IN ('RJ','MG','ES') THEN
SET v_frete = 25;
ELSEIF p_uf IN ('PR','SC','RS') THEN
SET v_frete = 30;
ELSE
SET v_frete = 45;
END IF;

RETURN v_frete;
END $$

DELIMITER ;

SELECT fn_frete('SP', 100.00),     -- 15.00
       fn_frete('MG', 100.00),     -- 25.00
       fn_frete('RS', 100.00),     -- 30.00
       fn_frete('AM', 100.00),     -- 45.00
       fn_frete('AM', 300.00);     -- 0.00


-- --------------------------------------------------------------------
-- 3. fn_preco_com_imposto: preço com o imposto somado (alíquota em %)
--    Aula 05, exercício 1.
-- --------------------------------------------------------------------
DROP FUNCTION IF EXISTS fn_preco_com_imposto;
CREATE FUNCTION fn_preco_com_imposto(p_preco DECIMAL(10, 2), p_aliquota DECIMAL(5,2))
RETURNS DECIMAL(10, 2)
DETERMINISTIC                                                                                  -- função de imposto
RETURN ROUND(p_preco + (p_preco*p_aliquota/100),2);

SELECT fn_preco_com_imposto(100, 18),     -- 118.00
       fn_preco_com_imposto(250, 18),     -- 295.00
       fn_preco_com_imposto(80, 0);       -- 80.00

SELECT nome as PRODUTO,
             preco as "PREÇO",                                 -- consultar preço com imposto
             fn_preco_com_imposto(preco, 18) AS
PRECO_COM_IMPOSTO
             FROM produtos
             WHERE categoria = "ELETRÔNICOS";


-- --------------------------------------------------------------------
-- 4. fn_faixa_preco: faixa de preço do produto
--    Aula 05, exercício 2.
-- --------------------------------------------------------------------
DROP FUNCTION IF EXISTS fn_faixa_preco;
CREATE FUNCTION fn_faixa_preco(p_preco DECIMAL(10,2))
RETURNS VARCHAR(20)
DETERMINISTIC
RETURN CASE
    WHEN p_preco < 50 THEN "Econômico"
    WHEN p_preco < 200 THEN "Intermediário"
    WHEN p_preco < 1000 THEN "Premium"
    ELSE "Luxo"
    END;

SELECT fn_faixa_preco(49.99),      -- Econômico
       fn_faixa_preco(50),         -- Intermediário
       fn_faixa_preco(199.99),     -- Intermediário
       fn_faixa_preco(1000);       -- Luxo

SELECT fn_faixa_preco(preco) AS Faixa,
COUNT(*) AS Produto
FROM produtos GROUP BY Faixa ORDER BY MIN(preco);   -- Econômico 24 | Intermediário 28 | Premium 15 | Luxo 1


-- --------------------------------------------------------------------
-- 5. Consultas
-- --------------------------------------------------------------------

-- os 3 alimentos mais caros
SELECT nome, preco
FROM produtos
WHERE categoria = 'Alimentos'
ORDER BY preco DESC
LIMIT 3;

-- categorias com preço médio acima de R$ 200
SELECT categoria,
    AVG(preco) AS media
FROM produtos
GROUP BY categoria
HAVING media > 200;

-- funções que ficaram guardadas no banco
SHOW FUNCTION STATUS WHERE Db = 'loja_teste';
