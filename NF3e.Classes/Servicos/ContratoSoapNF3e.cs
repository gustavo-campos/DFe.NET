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

namespace NF3e.Classes.Servicos
{
    /// <summary>
    /// Nome do serviço e nome da operação que compõem o namespace e a soapAction de um webservice da NF3e
    /// (namespace <c>http://www.portalfiscal.inf.br/nf3e/wsdl/{NomeServico}</c>; soapAction <c>{namespace}/{NomeOperacao}</c>).
    /// </summary>
    /// <remarks>
    /// Os autorizadores não publicam todos o mesmo WSDL (MOC Visão Geral §3.4 define só o padrão das mensagens).
    /// Conferido nos <c>?wsdl</c> de homologação e produção em 21/12/2026:
    /// <list type="bullet">
    /// <item><description>SVRS e MS: <c>NF3eRecepcaoSinc/nf3eRecepcao</c>, <c>NF3eConsulta/nf3eConsultaNF</c>,
    /// <c>NF3eStatusServico/nf3eStatusServicoNF</c>, <c>NF3eRecepcaoEvento/nf3eRecepcaoEvento</c>.</description></item>
    /// <item><description>MG e PR: mesmos namespaces, operações com inicial maiúscula (<c>NF3eRecepcao</c>,
    /// <c>NF3eConsultaNF</c>, <c>NF3eStatusServicoNF</c>, <c>NF3eRecepcaoEvento</c>).</description></item>
    /// <item><description>MT: namespaces <c>NF3eRecepcao</c> (recepção) e <c>NF3eConsultaNF</c> (consulta), operações
    /// iguais às da SVRS.</description></item>
    /// </list>
    /// </remarks>
    public sealed class ContratoSoapNF3e
    {
        /// <summary>
        /// Cria o contrato SOAP de um webservice.
        /// </summary>
        /// <param name="nomeServico">Nome do serviço no namespace do WSDL, ex.: <c>NF3eRecepcaoSinc</c>.</param>
        /// <param name="nomeOperacao">Nome da operação na soapAction, ex.: <c>nf3eRecepcao</c>.</param>
        /// <exception cref="ArgumentException">Quando um dos nomes está vazio.</exception>
        public ContratoSoapNF3e(string nomeServico, string nomeOperacao)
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
