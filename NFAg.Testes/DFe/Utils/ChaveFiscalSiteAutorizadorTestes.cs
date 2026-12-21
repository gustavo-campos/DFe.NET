/********************************************************************************/
/* Projeto: Biblioteca ZeusNFe                                                  */
/* Biblioteca C# para emissão de Nota Fiscal Eletrônica - NFe e Nota Fiscal de  */
/* Consumidor Eletrônica - NFC-e (http://www.nfe.fazenda.gov.br)                */
/*                                                                              */
/* Direitos Autorais Reservados (c) 2014 Adenilton Batista da Silva             */
/*                                       Zeusdev Tecnologia LTDA ME             */
/*                                                                              */
/*  Você pode obter a última versão desse arquivo no GitHub                     */
/* localizado em https://github.com/adeniltonbs/Zeus.Net.NFe.NFCe               */
/*                                                                              */
/*                                                                              */
/*  Esta biblioteca é software livre; você pode redistribuí-la e/ou modificá-la */
/* sob os termos da Licença Pública Geral Menor do GNU conforme publicada pela  */
/* Free Software Foundation; tanto a versão 2.1 da Licença, ou (a seu critério) */
/* qualquer versão posterior.                                                   */
/*                                                                              */
/*  Esta biblioteca é distribuída na expectativa de que seja útil, porém, SEM   */
/* NENHUMA GARANTIA; nem mesmo a garantia implícita de COMERCIABILIDADE OU      */
/* ADEQUAÇÃO A UMA FINALIDADE ESPECÍFICA. Consulte a Licença Pública Geral Menor*/
/* do GNU para mais detalhes. (Arquivo LICENÇA.TXT ou LICENSE.TXT)              */
/*                                                                              */
/*  Você deve ter recebido uma cópia da Licença Pública Geral Menor do GNU junto*/
/* com esta biblioteca; se não, escreva para a Free Software Foundation, Inc.,  */
/* no endereço 59 Temple Street, Suite 330, Boston, MA 02111-1307 USA.          */
/* Você também pode obter uma copia da licença em:                              */
/* http://www.opensource.org/licenses/lgpl-license.php                          */
/*                                                                              */
/* Zeusdev Tecnologia LTDA ME - adenilton@zeusautomacao.com.br                  */
/* http://www.zeusautomacao.com.br/                                             */
/* Rua Comendador Francisco josé da Cunha, 111 - Itabaiana - SE - 49500-000     */
/********************************************************************************/

using System;
using System.Xml.Serialization;
using DFe.Classes.Entidades;
using DFe.Classes.Flags;
using DFe.Utils;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NFAg.Testes.DFe.Utils;

/// <summary>
/// Testes de <see cref="ChaveFiscal.ObterChaveComSiteAutorizador"/> (chave da NFAg, com o campo nSiteAutoriz) e do
/// modelo <see cref="ModeloDocumento.NFAg"/> (75).
/// </summary>
[TestClass]
public class ChaveFiscalSiteAutorizadorTestes
{
    [TestMethod("Dada uma chave gerada, quando separada nos campos, então segue a composição do MOC VG §2.1.3")]
    public void DadaChaveGeradaQuandoSeparadaEntaoSegueComposicaoDoMoc()
    {
        // Arrange
        var dataEmissao = new DateTimeOffset(2026, 3, 1, 0, 0, 0, TimeSpan.FromHours(-3));

        // Act
        var chave = ChaveFiscal.ObterChaveComSiteAutorizador(Estado.RS, dataEmissao, "08467115000100", ModeloDocumento.NFAg, 1, 75724573, 2, 7, 1).Chave;

        // Assert
        Assert.AreEqual(44, chave.Length);
        Assert.AreEqual("43", chave.Substring(0, 2), "cUF");
        Assert.AreEqual("2603", chave.Substring(2, 4), "AAMM");
        Assert.AreEqual("08467115000100", chave.Substring(6, 14), "CNPJ");
        Assert.AreEqual("75", chave.Substring(20, 2), "mod");
        Assert.AreEqual("001", chave.Substring(22, 3), "serie");
        Assert.AreEqual("075724573", chave.Substring(25, 9), "nNF");
        Assert.AreEqual("2", chave.Substring(34, 1), "tpEmis");
        Assert.AreEqual("7", chave.Substring(35, 1), "nSiteAutoriz");
        Assert.AreEqual("0000001", chave.Substring(36, 7), "cNF");
        Assert.IsTrue(ChaveFiscal.ChaveValida(chave), "DV");
    }

    [TestMethod("Dado um CNPJ alfanumérico, quando gerada a chave, então o CNPJ entra literal e o DV usa o valor ASCII - 48")]
    public void DadoCnpjAlfanumericoQuandoGeradaChaveEntaoCnpjLiteralEDvValido()
    {
        // Arrange
        var dataEmissao = new DateTimeOffset(2026, 12, 15, 10, 0, 0, TimeSpan.FromHours(-3));

        // Act
        var dados = ChaveFiscal.ObterChaveComSiteAutorizador(Estado.GO, dataEmissao, "PC3D315K000193", ModeloDocumento.NFAg, 1, 1, 1, 0, 1);

        // Assert
        Assert.AreEqual("PC3D315K000193", dados.Chave.Substring(6, 14));
        Assert.AreEqual("75", dados.Chave.Substring(20, 2));
        Assert.IsTrue(ChaveFiscal.ChaveValida(dados.Chave));
        Assert.AreEqual(dados.DigitoVerificador.ToString(), dados.Chave.Substring(43, 1));
    }

    [TestMethod("Dado um CNPJ ausente ou fora de 14 posições, quando gerada a chave, então lança ArgumentException")]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("1234567800019")]
    [DataRow("123456780001900")]
    public void DadoCnpjInvalidoQuandoGeradaChaveEntaoLancaArgumentException(string? cnpj)
    {
        // Arrange
        var dataEmissao = DateTimeOffset.Now;

        // Act / Assert
        Assert.ThrowsException<ArgumentException>(() => ChaveFiscal.ObterChaveComSiteAutorizador(Estado.RS, dataEmissao, cnpj!, ModeloDocumento.NFAg, 1, 1, 1, 0, 1));
    }

    [TestMethod("Dado um campo numérico fora da faixa, quando gerada a chave, então lança ArgumentOutOfRangeException com o nome do campo")]
    [DataRow(-1, 1L, 1, 0, 1, "serie")]
    [DataRow(1000, 1L, 1, 0, 1, "serie")]
    [DataRow(1, 0L, 1, 0, 1, "numero")]
    [DataRow(1, 1000000000L, 1, 0, 1, "numero")]
    [DataRow(1, 1L, -1, 0, 1, "tipoEmissao")]
    [DataRow(1, 1L, 10, 0, 1, "tipoEmissao")]
    [DataRow(1, 1L, 1, -1, 1, "nSiteAutoriz")]
    [DataRow(1, 1L, 1, 10, 1, "nSiteAutoriz")]
    [DataRow(1, 1L, 1, 0, -1, "codigoNumerico")]
    [DataRow(1, 1L, 1, 0, 10000000, "codigoNumerico")]
    public void DadoCampoForaDaFaixaQuandoGeradaChaveEntaoLancaArgumentOutOfRange(int serie, long numero, int tipoEmissao, int nSiteAutoriz, int codigoNumerico, string parametro)
    {
        // Arrange
        var dataEmissao = DateTimeOffset.Now;

        // Act
        var excecao = Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
            ChaveFiscal.ObterChaveComSiteAutorizador(Estado.RS, dataEmissao, "12345678000190", ModeloDocumento.NFAg, serie, numero, tipoEmissao, nSiteAutoriz, codigoNumerico));

        // Assert
        Assert.AreEqual(parametro, excecao.ParamName);
    }

    [TestMethod("Dados os limites válidos dos campos, quando gerada a chave, então não lança e a chave tem 44 posições")]
    public void DadosLimitesValidosQuandoGeradaChaveEntaoNaoLanca()
    {
        // Arrange
        var dataEmissao = new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);

        // Act
        var minimo = ChaveFiscal.ObterChaveComSiteAutorizador(Estado.MT, dataEmissao, "12345678000190", ModeloDocumento.NFAg, 0, 1, 0, 0, 0);
        var maximo = ChaveFiscal.ObterChaveComSiteAutorizador(Estado.MT, dataEmissao, "12345678000190", ModeloDocumento.NFAg, 999, 999999999, 9, 9, 9999999);

        // Assert
        Assert.AreEqual(44, minimo.Chave.Length);
        Assert.AreEqual(44, maximo.Chave.Length);
        Assert.AreEqual("9999999999999999", maximo.Chave.Substring(22, 3) + maximo.Chave.Substring(25, 9) + maximo.Chave.Substring(34, 1) + maximo.Chave.Substring(35, 1) + maximo.Chave.Substring(36, 2));
    }

    [TestMethod("Dado o modelo NFAg, quando lido o valor e o XmlEnum, então ambos são 75")]
    public void DadoModeloNFAgQuandoLidoValorEntaoE75()
    {
        // Arrange
        var membro = typeof(ModeloDocumento).GetField(nameof(ModeloDocumento.NFAg))!;

        // Act
        var atributo = (XmlEnumAttribute)Attribute.GetCustomAttribute(membro, typeof(XmlEnumAttribute))!;

        // Assert
        Assert.AreEqual(75, (int)ModeloDocumento.NFAg);
        Assert.AreEqual("75", atributo.Name);
    }

    [TestMethod("Dado o exemplo do MOC da NFAg (Visão Geral §7.4), quando validado o DV, então o dígito 5 confere e outro dígito não")]
    [DataRow("52060433009911002506550120000007800267301615", true)]
    [DataRow("52060433009911002506550120000007800267301614", false)]
    public void DadoExemploDoMocQuandoValidadoDvEntaoConfere(string chave, bool valida)
    {
        // Arrange / Act
        var resultado = ChaveFiscal.ChaveValida(chave);

        // Assert
        Assert.AreEqual(valida, resultado);
    }

}
