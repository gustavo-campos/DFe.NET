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

namespace NFCom.Classes.Informacoes
{
    /// <summary>#1 - infNFCom - Informações da NFCom.</summary>
    [Serializable]
    public class InfNFCom
    {
        /// <summary>#2 - versao - Versão do leiaute (TVerNFCom, "1.00")</summary>
        [XmlAttribute("versao")]
        public string versao { get; set; }

        /// <summary>#3 - Id - Identificador da tag a ser assinada: chave de acesso da NFCom precedida do literal "NFCom"</summary>
        [XmlAttribute("Id")]
        public string Id { get; set; }

        /// <summary>#4 - ide - Identificação da NFCom (ver <see cref="IdeNFCom"/>)</summary>
        [XmlElement("ide")]
        public IdeNFCom ide { get; set; }

        /// <summary>#24 - emit - Identificação do Emitente do documento fiscal (ver <see cref="EmitNFCom"/>)</summary>
        [XmlElement("emit")]
        public EmitNFCom emit { get; set; }

        /// <summary>#42 - dest - Identificação do destinatário / assinante (ver <see cref="DestNFCom"/>)</summary>
        [XmlElement("dest")]
        public DestNFCom dest { get; set; }

        /// <summary>#61 - assinante - Dados do assinante (ver <see cref="AssinanteNFCom"/>)</summary>
        [XmlElement("assinante")]
        public AssinanteNFCom assinante { get; set; }

        /// <summary>#75 - gSub - Grupo de informações da substituição (opcional) (ver <see cref="GSubNFCom"/>)</summary>
        [XmlElement("gSub")]
        public GSubNFCom gSub { get; set; }

        /// <summary>#85 - gCofat - Grupo de Informações do Cofaturamento (opcional) (ver <see cref="GCofatNFCom"/>)</summary>
        [XmlElement("gCofat")]
        public GCofatNFCom gCofat { get; set; }

        /// <summary>#87 - det - Detalhamento de Produtos e Serviços (1-990; até 990 itens conforme NT 2025.001 v1.14a) (ver <see cref="DetNFCom"/>)</summary>
        [XmlElement("det")]
        public List<DetNFCom> det { get; set; }

        /// <summary>pgtoVinc - Grupo de informações da vinculação com a transação de pagamento (opcional; NT 2026.001 v1.01, sem nº no MOC) (ver <see cref="PgtoVinc"/>)</summary>
        [XmlElement("pgtoVinc")]
        public PgtoVinc pgtoVinc { get; set; }

        /// <summary>#201 - total - Dados dos totais da NFCom (ver <see cref="TotalNFCom"/>)</summary>
        [XmlElement("total")]
        public TotalNFCom total { get; set; }

        /// <summary>#220 - gFidelidade - Grupo de informações do programa de fidelidade do assinante (opcional) (ver <see cref="GFidelidade"/>)</summary>
        [XmlElement("gFidelidade")]
        public GFidelidade gFidelidade { get; set; }

        /// <summary>#225 - gFat - Grupo de informações de controle da Fatura (choice com gFatCentral; ambos opcionais) (ver <see cref="GFat"/>)</summary>
        [XmlElement("gFat")]
        public GFat gFat { get; set; }

        /// <summary>#248 - gFatCentral - Grupo de informações do Faturamento Centralizado (choice com gFat; ambos opcionais) (ver <see cref="GFatCentral"/>)</summary>
        [XmlElement("gFatCentral")]
        public GFatCentral gFatCentral { get; set; }

        /// <summary>#251 - autXML - Autorizados para download do XML do DF-e (0-10) (ver <see cref="AutXML"/>)</summary>
        [XmlElement("autXML")]
        public List<AutXML> autXML { get; set; }

        /// <summary>#254 - infAdic - Informações Adicionais (opcional) (ver <see cref="InfAdic"/>)</summary>
        [XmlElement("infAdic")]
        public InfAdic infAdic { get; set; }

        /// <summary>#257 - gRespTec - Informações do Responsável Técnico pela emissão do DF-e (opcional) (ver <see cref="RespTec"/>)</summary>
        [XmlElement("gRespTec")]
        public RespTec gRespTec { get; set; }
    }
}
