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
using System.ComponentModel;
using System.Xml.Serialization;

namespace NF3e.Classes.Flags
{
    /// <summary>Subclasse de Consumo da Unidade Consumidora (tag tpSubClasse, tipo TSubClasse; MOC Anexo I #62; código 29 incluído pela NT 2025.001 v1.14a, seção 14).</summary>
    public enum SubclasseConsumo
    {
        /// <summary>01 - Residencial</summary>
        [XmlEnum("01")]
        [Description("Residencial")]
        Residencial = 1,

        /// <summary>02 - Residencial baixa renda</summary>
        [XmlEnum("02")]
        [Description("Residencial baixa renda")]
        ResidencialBaixaRenda = 2,

        /// <summary>03 - Residencial baixa renda indígena</summary>
        [XmlEnum("03")]
        [Description("Residencial baixa renda indígena")]
        ResidencialBaixaRendaIndigena = 3,

        /// <summary>04 - Residencial baixa renda quilombola</summary>
        [XmlEnum("04")]
        [Description("Residencial baixa renda quilombola")]
        ResidencialBaixaRendaQuilombola = 4,

        /// <summary>05 - Residencial baixa renda benefício de prestação continuada da assistência social</summary>
        [XmlEnum("05")]
        [Description("Residencial baixa renda benefício de prestação continuada da assistência social")]
        ResidencialBaixaRendaBeneficioPrestacaoContinuada = 5,

        /// <summary>06 - Residencial baixa renda multifamiliar</summary>
        [XmlEnum("06")]
        [Description("Residencial baixa renda multifamiliar")]
        ResidencialBaixaRendaMultifamiliar = 6,

        /// <summary>07 - Comercial</summary>
        [XmlEnum("07")]
        [Description("Comercial")]
        Comercial = 7,

        /// <summary>08 - Serviços de transporte, exceto tração elétrica</summary>
        [XmlEnum("08")]
        [Description("Serviços de transporte, exceto tração elétrica")]
        ServicosTransporte = 8,

        /// <summary>09 - Serviços de comunicação e telecomunicação</summary>
        [XmlEnum("09")]
        [Description("Serviços de comunicação e telecomunicação")]
        ServicosComunicacaoTelecomunicacao = 9,

        /// <summary>10 - Associação e entidades filantrópicas</summary>
        [XmlEnum("10")]
        [Description("Associação e entidades filantrópicas")]
        AssociacaoEntidadesFilantropicas = 10,

        /// <summary>11 - Templos religiosos</summary>
        [XmlEnum("11")]
        [Description("Templos religiosos")]
        TemplosReligiosos = 11,

        /// <summary>12 - Administração condominial: iluminação e instalações de uso comum de prédio ou conjunto de edificações</summary>
        [XmlEnum("12")]
        [Description("Administração condominial: iluminação e instalações de uso comum de prédio ou conjunto de edificações")]
        AdministracaoCondominial = 12,

        /// <summary>13 - Iluminação em rodovias solicitada por quem detenha concessão ou autorização para administração em rodovias</summary>
        [XmlEnum("13")]
        [Description("Iluminação em rodovias solicitada por quem detenha concessão ou autorização para administração em rodovias")]
        IluminacaoRodovias = 13,

        /// <summary>14 - Semáforos, radares e câmeras de monitoramento de trânsito</summary>
        [XmlEnum("14")]
        [Description("Semáforos, radares e câmeras de monitoramento de trânsito")]
        SemaforosRadaresCameras = 14,

        /// <summary>15 - Outros serviços e outras atividades da classe comercial</summary>
        [XmlEnum("15")]
        [Description("Outros serviços e outras atividades da classe comercial")]
        OutrosServicosClasseComercial = 15,

        /// <summary>16 - Agropecuária rural</summary>
        [XmlEnum("16")]
        [Description("Agropecuária rural")]
        AgropecuariaRural = 16,

        /// <summary>17 - Agropecuária urbana</summary>
        [XmlEnum("17")]
        [Description("Agropecuária urbana")]
        AgropecuariaUrbana = 17,

        /// <summary>18 - Residencial rural</summary>
        [XmlEnum("18")]
        [Description("Residencial rural")]
        ResidencialRural = 18,

        /// <summary>19 - Cooperativa de eletrificação rural</summary>
        [XmlEnum("19")]
        [Description("Cooperativa de eletrificação rural")]
        CooperativaEletrificacaoRural = 19,

        /// <summary>20 - Agroindustrial</summary>
        [XmlEnum("20")]
        [Description("Agroindustrial")]
        Agroindustrial = 20,

        /// <summary>21 - Serviço público de irrigação rural</summary>
        [XmlEnum("21")]
        [Description("Serviço público de irrigação rural")]
        ServicoPublicoIrrigacaoRural = 21,

        /// <summary>22 - Escola agrotécnica</summary>
        [XmlEnum("22")]
        [Description("Escola agrotécnica")]
        EscolaAgrotecnica = 22,

        /// <summary>23 - Aquicultura</summary>
        [XmlEnum("23")]
        [Description("Aquicultura")]
        Aquicultura = 23,

        /// <summary>24 - Poder público Federal</summary>
        [XmlEnum("24")]
        [Description("Poder público Federal")]
        PoderPublicoFederal = 24,

        /// <summary>25 - Poder Público Estadual ou Distrital</summary>
        [XmlEnum("25")]
        [Description("Poder Público Estadual ou Distrital")]
        PoderPublicoEstadualDistrital = 25,

        /// <summary>26 - Poder público Municipal</summary>
        [XmlEnum("26")]
        [Description("Poder público Municipal")]
        PoderPublicoMunicipal = 26,

        /// <summary>27 - Tração Elétrica</summary>
        [XmlEnum("27")]
        [Description("Tração Elétrica")]
        TracaoEletrica = 27,

        /// <summary>28 - Água, esgoto ou saneamento</summary>
        [XmlEnum("28")]
        [Description("Água, esgoto ou saneamento")]
        AguaEsgotoSaneamento = 28,

        /// <summary>29 - Residencial Desconto Social (NT 2025.001 v1.14a, seção 14)</summary>
        [XmlEnum("29")]
        [Description("Residencial Desconto Social (NT 2025.001 v1.14a, seção 14)")]
        ResidencialDescontoSocial = 29,

        /// <summary>99 - Outros</summary>
        [XmlEnum("99")]
        [Description("Outros")]
        Outros = 99
    }
}
