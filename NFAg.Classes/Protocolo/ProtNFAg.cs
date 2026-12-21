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
using DFe.Classes.Assinatura;

namespace NFAg.Classes.Protocolo
{
    /// <summary>
    /// PR01 - protNFAg - Protocolo de status resultado do processamento da NFAg (TProtNFAg, nfagTiposBasico_v1.00.xsd;
    /// MOC Visão Geral 1.00l, cap. 4, Serviço de Recepção NFAg, "Leiaute de NFAg processada").
    /// </summary>
    [Serializable]
    [XmlRoot("protNFAg", Namespace = "http://www.portalfiscal.inf.br/nfag")]
    public class ProtNFAg
    {
        /// <summary>PR02 - versao - Versão do leiaute (TVerNFAg, "1.00").</summary>
        [XmlAttribute("versao")]
        public string versao { get; set; } = "1.00";

        /// <summary>PR03 - infProt - Informações do protocolo de resposta.</summary>
        [XmlElement("infProt")]
        public InfProtNFAg infProt { get; set; }

        /// <summary>PR13 - infFisco - Mensagem do Fisco para o contribuinte. Opcional.</summary>
        [XmlElement("infFisco")]
        public InfFiscoNFAg infFisco { get; set; }

        /// <summary>PR16 - Signature - Assinatura XML do grupo infProt; a decisão de assinar fica a critério da UF. Opcional.</summary>
        [XmlElement("Signature", Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public Signature Signature { get; set; }
    }
}
