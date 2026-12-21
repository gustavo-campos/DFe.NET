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

namespace NFAg.Classes.Servicos
{
    /// <summary>
    /// Nome do serviço e nome da operação que compõem o namespace e a soapAction de um webservice da NFAg
    /// (namespace <c>http://www.portalfiscal.inf.br/nfag/wsdl/{NomeServico}</c>; soapAction <c>{namespace}/{NomeOperacao}</c>).
    /// </summary>
    /// <remarks>
    /// A SVRS é o único autorizador da NFAg e publica, em homologação e produção (conferido nos <c>?wsdl</c> em 21/12/2026):
    /// <c>NFAgRecepcao/nfagRecepcao</c>, <c>NFAgConsulta/nfagConsultaNF</c>, <c>NFAgStatusServico/nfagStatusServicoNF</c> e
    /// <c>NFAgRecepcaoEvento/nfagRecepcaoEvento</c>. O contrato existe para que um endereço próprio (ex.: servidor simulado ou
    /// um autorizador futuro com WSDL diferente) informe outros nomes sem alterar a biblioteca.
    /// </remarks>
    public sealed class ContratoSoapNFAg
    {
        /// <summary>
        /// Cria o contrato SOAP de um webservice.
        /// </summary>
        /// <param name="nomeServico">Nome do serviço no namespace do WSDL, ex.: <c>NFAgRecepcao</c>.</param>
        /// <param name="nomeOperacao">Nome da operação na soapAction, ex.: <c>nfagRecepcao</c>.</param>
        /// <exception cref="ArgumentException">Quando um dos nomes está vazio.</exception>
        public ContratoSoapNFAg(string nomeServico, string nomeOperacao)
        {
            if (string.IsNullOrWhiteSpace(nomeServico)) throw new ArgumentException("O nome do serviço deve ser informado.", nameof(nomeServico));
            if (string.IsNullOrWhiteSpace(nomeOperacao)) throw new ArgumentException("O nome da operação deve ser informado.", nameof(nomeOperacao));
            NomeServico = nomeServico;
            NomeOperacao = nomeOperacao;
        }

        /// <summary>Nome do serviço, que compõe o namespace do WSDL.</summary>
        public string NomeServico { get; }

        /// <summary>Nome da operação, que compõe a soapAction.</summary>
        public string NomeOperacao { get; }
    }
}
