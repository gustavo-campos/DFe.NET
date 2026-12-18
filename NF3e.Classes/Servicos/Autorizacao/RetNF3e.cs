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
using NF3e.Classes.Protocolo;

namespace NF3e.Classes.Servicos.Autorizacao
{
    /// <summary>
    /// BR01 - retNF3e - Retorno do Pedido de Autorização (recepção síncrona) da NF3e (TRetNF3e, retNF3e_v1.00.xsd;
    /// MOC Visão Geral §4.3.2).
    /// </summary>
    [Serializable]
    [XmlRoot("retNF3e", Namespace = "http://www.portalfiscal.inf.br/nf3e")]
    public class RetNF3e
    {
        /// <summary>BR02 - versao - Versão do leiaute (TVerNF3e, "1.00").</summary>
        [XmlAttribute("versao")]
        public string versao { get; set; } = "1.00";

        /// <summary>BR03 - tpAmb - Identificação do Ambiente: 1 - Produção / 2 - Homologação.</summary>
        [XmlElement("tpAmb")]
        public TipoAmbiente tpAmb { get; set; }

        /// <summary>BR04 - cUF - Código da UF que atendeu à solicitação (TCodUfIBGE).</summary>
        [XmlElement("cUF")]
        public Estado cUF { get; set; }

        /// <summary>BR05 - verAplic - Versão do Aplicativo que recebeu a NF3e (TVerAplic, 1-20).</summary>
        [XmlElement("verAplic")]
        public string verAplic { get; set; }

        /// <summary>BR06 - cStat - Código do status da resposta (TStat).</summary>
        [XmlElement("cStat")]
        public int cStat { get; set; }

        /// <summary>BR07 - xMotivo - Descrição literal do status da resposta (TMotivo, 1-255).</summary>
        [XmlElement("xMotivo")]
        public string xMotivo { get; set; }

        /// <summary>BR08 - protNF3e - Resposta ao processamento da NF3e (TProtNF3e, ver <see cref="ProtNF3e"/>). Opcional.</summary>
        [XmlElement("protNF3e")]
        public ProtNF3e protNF3e { get; set; }
    }
}
