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
using System.Collections.Generic;
using System.Xml.Serialization;
using DFe.Classes.Entidades;
using DFe.Classes.Flags;
using NFAg.Classes.Protocolo;
using NFAg.Classes.Servicos.Evento;

namespace NFAg.Classes.Servicos.Consulta
{
    /// <summary>
    /// DR01 - retConsSitNFAg - Retorno do Pedido de Consulta da Situação Atual da NFAg (TRetConsSitNFAg,
    /// retConsSitNFAg_v1.00.xsd; MOC Visão Geral 1.00l, cap. 4, Serviço de Consulta Situação da NFAg).
    /// </summary>
    [Serializable]
    [XmlRoot("retConsSitNFAg", Namespace = "http://www.portalfiscal.inf.br/nfag")]
    public class RetConsSitNFAg
    {
        /// <summary>DR02 - versao - Versão do leiaute (TVerConsSitNFAg, "1.00").</summary>
        [XmlAttribute("versao")]
        public string versao { get; set; } = "1.00";

        /// <summary>DR03 - tpAmb - Identificação do Ambiente: 1 - Produção / 2 - Homologação.</summary>
        [XmlElement("tpAmb")]
        public TipoAmbiente tpAmb { get; set; }

        /// <summary>DR04 - verAplic - Versão do Aplicativo que processou a consulta (TVerAplic, 1-20).</summary>
        [XmlElement("verAplic")]
        public string verAplic { get; set; }

        /// <summary>DR05 - cStat - Código do status da resposta (TStat).</summary>
        [XmlElement("cStat")]
        public int cStat { get; set; }

        /// <summary>DR06 - xMotivo - Descrição literal do status da resposta (TMotivo, 1-255).</summary>
        [XmlElement("xMotivo")]
        public string xMotivo { get; set; }

        /// <summary>DR07 - cUF - Código da UF que atendeu à solicitação (TCodUfIBGE).</summary>
        [XmlElement("cUF")]
        public Estado cUF { get; set; }

        /// <summary>
        /// DR08 - protNFAg - Protocolo de autorização de uso da NFAg. Opcional.
        /// <para>No XSD é um elemento com atributo <c>versao</c> ("1.00") e conteúdo <c>xs:any processContents="skip"</c>
        /// ("Retornar protNFAg da versão correspondente da NFAg autorizada"); aqui é tipado como <see cref="ProtNFAg"/>
        /// (versao + infProt + infFisco + Signature), que é a forma do protNFAg da versão 1.00.</para>
        /// </summary>
        [XmlElement("protNFAg")]
        public ProtNFAg protNFAg { get; set; }

        /// <summary>
        /// DR09 - procEventoNFAg - Informações dos eventos e respectivo protocolo de registro de evento (0-N).
        /// <para>No XSD é um elemento com atributo <c>versao</c> ("1.00") e conteúdo <c>xs:any processContents="skip"</c>
        /// ("Retornar procEventoNFAg da versão correspondente do evento NFAg autorizado"); aqui é tipado como
        /// <see cref="ProcEventoNFAg"/> (versao + eventoNFAg + retEventoNFAg).</para>
        /// </summary>
        [XmlElement("procEventoNFAg")]
        public List<ProcEventoNFAg> procEventoNFAg { get; set; }
    }
}
