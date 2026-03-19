using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class DialogueManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public Button nextButton;
    public TextMeshProUGUI nextButtonText;
    public TextMeshProUGUI housemanipulation;

    [Header("UI References Translate")]
    public TextMeshProUGUI wash1;
    public TextMeshProUGUI wash2;
    public TextMeshProUGUI wash3;
    public TextMeshProUGUI wash4;
    public TextMeshProUGUI wash5;
    public TextMeshProUGUI washtwo1;
    public TextMeshProUGUI washtwo2;
    public TextMeshProUGUI washtwo3;
    public TextMeshProUGUI washtwo4;
    public TextMeshProUGUI washtwo5;
    public TextMeshProUGUI washtree1;
    public TextMeshProUGUI washtree2;
    public TextMeshProUGUI washtree3;
    public TextMeshProUGUI washtree4;
    public TextMeshProUGUI washtree5;
    public TextMeshProUGUI washingbutton1t1;
    public TextMeshProUGUI washingbutton1t2;
    public TextMeshProUGUI washingbutton2t1;
    public TextMeshProUGUI washingbutton2t2;
    public TextMeshProUGUI washingbutton3t1;
    public TextMeshProUGUI washingbutton3t2;
    public TextMeshProUGUI washingtxt1;
    public TextMeshProUGUI washingtxt2;
    public TextMeshProUGUI dish1;
    public TextMeshProUGUI dish2;
    public TextMeshProUGUI dish3;
    public TextMeshProUGUI dish4;
    public TextMeshProUGUI dish5;
    public TextMeshProUGUI dishtwo1;
    public TextMeshProUGUI dishtwo2;
    public TextMeshProUGUI dishtwo3;
    public TextMeshProUGUI dishtwo4;
    public TextMeshProUGUI dishtwo5;
    public TextMeshProUGUI dishtree1;
    public TextMeshProUGUI dishtree2;
    public TextMeshProUGUI dishtree3;
    public TextMeshProUGUI dishtree4;
    public TextMeshProUGUI dishtree5;
    public TextMeshProUGUI dishingbutton1t1;
    public TextMeshProUGUI dishingbutton1t2;
    public TextMeshProUGUI dishingbutton2t1;
    public TextMeshProUGUI dishingbutton2t2;
    public TextMeshProUGUI dishingbutton3t1;
    public TextMeshProUGUI dishingbutton3t2;
    public TextMeshProUGUI dishingtxt1;
    public TextMeshProUGUI dishingtxt2;
    public TextMeshProUGUI ac1;
    public TextMeshProUGUI ac2;
    public TextMeshProUGUI ac3;
    public TextMeshProUGUI ac4;
    public TextMeshProUGUI ac5;
    public TextMeshProUGUI actwo1;
    public TextMeshProUGUI acwo2;
    public TextMeshProUGUI actwo3;
    public TextMeshProUGUI actwo4;
    public TextMeshProUGUI actwo5;
    public TextMeshProUGUI actree1;
    public TextMeshProUGUI actree2;
    public TextMeshProUGUI actree3;
    public TextMeshProUGUI actree4;
    public TextMeshProUGUI actree5;
    public TextMeshProUGUI acingbutton1t1;
    public TextMeshProUGUI acingbutton1t2;
    public TextMeshProUGUI acingbutton2t1;
    public TextMeshProUGUI acingbutton2t2;
    public TextMeshProUGUI acingbutton3t1;
    public TextMeshProUGUI acingbutton3t2;
    public TextMeshProUGUI acingtxt1;
    public TextMeshProUGUI acingtxt2;
    public TextMeshProUGUI ev1;
    public TextMeshProUGUI ev2;
    public TextMeshProUGUI ev3;
    public TextMeshProUGUI ev4;
    public TextMeshProUGUI ev5;
    public TextMeshProUGUI evtwo1;
    public TextMeshProUGUI evwo2;
    public TextMeshProUGUI evtwo3;
    public TextMeshProUGUI evtwo4;
    public TextMeshProUGUI evtwo5;
    public TextMeshProUGUI evtree1;
    public TextMeshProUGUI evtree2;
    public TextMeshProUGUI evtree3;
    public TextMeshProUGUI evtree4;
    public TextMeshProUGUI evtree5;
    public TextMeshProUGUI evingbutton1t1;
    public TextMeshProUGUI evingbutton1t2;
    public TextMeshProUGUI evingbutton2t1;
    public TextMeshProUGUI evingbutton2t2;
    public TextMeshProUGUI evingbutton3t1;
    public TextMeshProUGUI evingbutton3t2;
    public TextMeshProUGUI evingtxt1;
    public TextMeshProUGUI evingtxt2;

    [Header("UI References Translate 2")]
    public TextMeshProUGUI refringtxt1;
    public TextMeshProUGUI refringtxt2;
    public TextMeshProUGUI refrigeratorpop;
    public TextMeshProUGUI washingpop;
    public TextMeshProUGUI evchargerpop;
    public TextMeshProUGUI acunitpop;
    public TextMeshProUGUI dishwasherpop;
    public TextMeshProUGUI finishresultspop;


    [Header("Typewriter Effect")]
    public float typingSpeed = 0.05f;

    [Header("Dialogue Content")]
    [TextArea(3, 10)]
    public string[] dialogues_EN;

    [TextArea(3, 10)]
    public string[] dialogues_PT;

    [TextArea(3, 10)]
    public string[] dialogues_ES;

    [TextArea(3, 10)]
    public string[] dialogues_DE;

    [TextArea(3, 10)]
    public string[] dialogues_SK;

    [TextArea(3, 10)]
    public string[] dialogues;

    [Header("Info Panels (assign in Inspector)")]
    public GameObject infoacPanel;
    public GameObject infowashPanel;
    public GameObject infochargPanel;
    public GameObject infoevPanel;
    public GameObject inforefriPanel;
    public GameObject infodishPanel;

    [Header("Materials")]
    public Material defaultMaterial;
    public Material specialMaterial;

    private int currentDialogueIndex = 0;
    private bool isTyping = false;
    private Coroutine typingCoroutine;

    private Dictionary<string, GameObject> tagToPanel;
    private GameObject currentlyHighlighted;

    private bool allowInfoInteraction = false;

    public static DialogueManager Instance { get; private set; }

    void Start()
    {
        Instance = this;

        if (nextButton != null)
        {
            switch (LanguageSwap.Current)
            {
                case "PT": nextButtonText.text = "Seguinte"; break;
                case "ES": nextButtonText.text = "Siguiente"; break;
                case "DE": nextButtonText.text = "Weiter"; break;
                case "SK": nextButtonText.text = "Ďalej"; break;
                default: nextButtonText.text = "Next"; break;
            }
            nextButton.onClick.AddListener(NextDialogue);


        }

        switch (LanguageSwap.Current)
        {
            case "PT":
                wash1.text = "Resultado da Escolha de Agendamento";
                wash2.text = "Rotina A – Muito bem, escolheste utilizar a máquina de lavar roupa quando a tarifa de eletricidade está baixa.";
                wash3.text = "Rotina A – 60% de poupança\r\nRotina B – 100% de poupança\r\nRotina C – 6,24 €/mês\r\n";
                wash4.text = "Custos/Poupanças Mensais da Máquina de Lavar Roupa";
                wash5.text = "Fechar";
                washtwo1.text = "Resultado da Escolha de Agendamento";
                washtwo2.text = "Rotina B – Excelente escolha, optaste por utilizar a máquina de lavar roupa quando a produção solar está no seu pico. A tua máquina usará apenas energia solar para lavar a roupa.";
                washtwo3.text = "Rotina A – 60% de poupança\r\nRotina B – 100% de poupança\r\nRotina C – 6,24 €/mês\r\n";
                washtwo4.text = "Custos/Poupanças Mensais da Máquina de Lavar Roupa";
                washtwo5.text = "Fechar";
                washtree1.text = "Resultado da Escolha de Agendamento";
                washtree2.text = "Rotina C – Lamentamos, mas esta não é a melhor opção. Esta rotina utilizou a máquina de lavar roupa quando a tarifa de eletricidade é mais elevada do que nas rotinas A ou B.";
                washtree3.text = "Rotina A – 60% de poupança\r\nRotina B – 100% de poupança\r\nRotina C – 6,24 €/mês\r\n";
                washtree4.text = "Custos/Poupanças Mensais da Máquina de Lavar Roupa";
                washtree5.text = "Fechar";
                washingbutton1t1.text = "Hora de Início: 06:00 | Hora de Fim: 07:30";
                washingbutton1t2.text = "Rotina A: Funcionamento de Manhã Cedo";
                washingbutton2t1.text = "Hora de Início: 14:30 | Hora de Fim: 16:00";
                washingbutton2t2.text = "Rotina B: Período de Baixa Tarifa ao Meio-Dia";
                washingbutton3t1.text = "Rotina C: Funcionamento Tardio";
                washingbutton3t2.text = "Hora de Início: 20:00 | Hora de Fim: 22:00";
                washingtxt1.text = "A máquina de lavar roupa é um eletrodoméstico flexível que pode ser programado para funcionar fora dos períodos de tarifa elétrica mais elevada. Ao transferir as lavagens para horas de menor procura, reduz-se o consumo de energia nos momentos em que a rede está sob maior pressão, como durante as tardes muito quentes de verão. Isto não só ajuda a reduzir as faturas de eletricidade, como também contribui para um sistema energético mais equilibrado e sustentável. No entanto, é importante garantir que os horários programados estejam alinhados com as rotinas da casa, de forma a evitar inconvenientes.";
                washingtxt2.text = "Agendamento da Máquina de Lavar Roupa";

                dish1.text = "Resultado da Escolha de Agendamento";
                dish2.text = "Rotina A – Muito bem, escolheste utilizar a máquina de lavar loiça quando a tarifa de eletricidade está baixa.";
                dish3.text = "Rotina A – 60% de poupança\r\nRotina B – 100% de poupança\r\nRotina C – 8,32 €/mês\r\n";
                dish4.text = "Custos/Poupanças Mensais da Máquina de Lavar Loiça";
                dish5.text = "Fechar";
                dishtwo1.text = "Resultado da Escolha de Agendamento";
                dishtwo2.text = "Rotina B – Excelente escolha, optaste por utilizar a máquina de lavar loiça quando a produção solar está no seu pico. A tua máquina usará apenas energia solar para lavar a loiça.";
                dishtwo3.text = "Rotina A – 60% de poupança\r\nRotina B – 100% de poupança\r\nRotina C – 8,32 €/mês\r\n";
                dishtwo4.text = "Custos/Poupanças Mensais da Máquina de Lavar Loiça";
                dishtwo5.text = "Fechar";
                dishtree1.text = "Resultado da Escolha de Agendamento";
                dishtree2.text = "Rotina C – Lamentamos, mas esta não é a melhor opção. Esta rotina utilizou a máquina de lavar loiça quando a tarifa de eletricidade é mais elevada do que nas rotinas A ou B.";
                dishtree3.text = "Rotina A – 60% de poupança\r\nRotina B – 100% de poupança\r\nRotina C – 8,32 €/mês\r\n";
                dishtree4.text = "Custos/Poupanças Mensais da Máquina de Lavar Loiça";
                dishtree5.text = "Fechar";
                dishingbutton1t1.text = "Hora de Início: 06:00 | Hora de Fim: 07:30";
                dishingbutton1t2.text = "Rotina A: Início de Manhã Cedo";
                dishingbutton2t1.text = "Hora de Início: 14:30 | Hora de Fim: 16:00";
                dishingbutton2t2.text = "Rotina B: Funcionamento Após o Almoço";
                dishingbutton3t1.text = "Hora de Início: 20:00 | Hora de Fim: 22:00";
                dishingbutton3t2.text = "Rotina C: Funcionamento Noturno";
                dishingtxt1.text = "A máquina de lavar loiça é um eletrodoméstico de elevado consumo energético que oferece grande potencial de flexibilidade do lado da procura. Como a lavagem da loiça geralmente não é sensível ao tempo, programar os ciclos para os períodos de tarifa reduzida pode resultar numa poupança significativa de energia e de custos. As opções de ciclo curto e início diferido melhoram ainda mais o desempenho, alinhando a utilização com os hábitos da casa.";
                dishingtxt2.text = "Agendamento da Máquina de Lavar Loiça";

                ac1.text = "Resultado da Escolha de Agendamento";
                ac2.text = "Rotina A – Muito bem, escolheste utilizar a bomba de calor quando a tarifa de eletricidade está baixa.";
                ac3.text = "Rotina A – 55% de poupança\r\nRotina B – 20,8 €/mês\r\nRotina C – 55% de poupança\r\n";
                ac4.text = "Custos/Poupanças Mensais da Bomba de Calor Ar-Ar";
                ac5.text = "Fechar";
                actwo1.text = "Resultado da Escolha de Agendamento";
                acwo2.text = "Rotina B – Lamentamos, mas esta não é a melhor opção. Esta rotina utiliza a bomba de calor quando a tarifa de eletricidade é mais elevada do que nas rotinas A ou C.";
                actwo3.text = "Rotina A – 55% de poupança\r\nRotina B – 20,8 €/mês\r\nRotina C – 55% de poupança\r\n";
                actwo4.text = "Custos/Poupanças Mensais da Bomba de Calor Ar-Ar";
                actwo5.text = "Fechar";
                actree1.text = "Resultado da Escolha de Agendamento";
                actree2.text = "Rotina C – Muito bem, escolheste utilizar a bomba de calor quando a tarifa de eletricidade está baixa.";
                actree3.text = "Rotina A – 55% de poupança\r\nRotina B – 20,8 €/mês\r\nRotina C – 55% de poupança\r\n";
                actree4.text = "Custos/Poupanças Mensais da Bomba de Calor Ar-Ar";
                actree5.text = "Fechar";
                acingbutton1t1.text = "Hora de Início: 05:00 | Hora de Fim: 07:00";
                acingbutton1t2.text = "Rotina A: Pré-Arrefecimento com Tarifa Reduzida";
                acingbutton2t1.text = "Hora de Início: 11:00 | Hora de Fim: 13:00";
                acingbutton2t2.text = "Rotina B: Funcionamento Limitado em Horas de Pico";
                acingbutton3t1.text = "Rotina C: Arrefecimento Tardio";
                acingbutton3t2.text = "Hora de Início: 22:00 | Hora de Fim: 24:00";
                acingtxt1.text = "O sistema de ar condicionado é um dos eletrodomésticos com maior consumo energético numa habitação, especialmente durante os dias de verão muito quentes. O agendamento eficiente da unidade interior de ar condicionado pode reduzir significativamente os custos de energia e evitar a sobrecarga da rede durante as horas de maior procura. Pré-arrefecer a casa antes dos períodos de pico e permitir uma ligeira subida da temperatura durante os intervalos com tarifa elevada ajuda a manter o conforto enquanto se reduz o consumo energético.";
                acingtxt2.text = "Agendamento da Unidade Interior de A.C.";

                ev1.text = "Resultado da Escolha de Agendamento";
                ev2.text = "Rotina A – Muito bem, escolheste utilizar o carregador de V.E. quando a tarifa de eletricidade está baixa.";
                ev3.text = "Rotina A – 58% de poupança\r\nRotina B – 93,6 €/mês\r\nRotina C – 58% de poupança\r\n";
                ev4.text = "Custos/Poupanças Mensais do Veículo Elétrico";
                ev5.text = "Fechar";
                evtwo1.text = "Resultado da Escolha de Agendamento";
                evwo2.text = "Rotina B – Lamentamos, mas esta não é a melhor opção. Esta rotina utiliza o carregador de V.E. quando a tarifa de eletricidade é mais elevada do que nas rotinas A ou C.";
                evtwo3.text = "Rotina A – 58% de poupança\r\nRotina B – 93,6 €/mês\r\nRotina C – 58% de poupança\r\n";
                evtwo4.text = "Custos/Poupanças Mensais do Veículo Elétrico";
                evtwo5.text = "Fechar";
                evtree1.text = "Resultado da Escolha de Agendamento";
                evtree2.text = "Rotina C – Muito bem, escolheste utilizar o carregador de V.E. quando a tarifa de eletricidade está baixa.";
                evtree3.text = "Rotina A – 58% de poupança\r\nRotina B – 93,6 €/mês\r\nRotina C – 58% de poupança\r\n";
                evtree4.text = "Custos/Poupanças Mensais do Veículo Elétrico";
                evtree5.text = "Fechar";
                evingbutton1t1.text = "Hora de Início: 00:00 | Hora de Fim: 07:00";
                evingbutton1t2.text = "Rotina A: Carregamento Durante a Noite";
                evingbutton2t1.text = "Hora de Início: 09:00 | Hora de Fim: 13:00";
                evingbutton2t2.text = "Rotina B: Carregamento de Manhã";
                evingbutton3t1.text = "Hora de Início: 22:00 | Hora de Fim: 00:00";
                evingbutton3t2.text = "Rotina C: Carregamento em Horário Tardio";
                evingtxt1.text = "O carregador de veículo elétrico é uma das principais fontes de consumo de energia numa habitação, especialmente durante a noite. Um agendamento inteligente do carregamento do V.E. pode reduzir os custos de energia e aliviar a pressão sobre a rede elétrica nas horas de pico. Carregar durante os períodos de menor procura, quando os preços são mais baixos e a procura é reduzida,  ajuda a manter a mobilidade, ao mesmo tempo que otimiza o uso de energia e contribui para a estabilidade da rede.";
                evingtxt2.text = "Agendamento do Carregador de V.E.";

                refringtxt1.text = "O frigorífico funciona de forma contínua para conservar os alimentos, sendo um dos poucos eletrodomésticos que não pode ser facilmente programado.\r\nEm vez de tentar gerir o seu funcionamento manualmente, a poupança de energia é mais eficaz quando se opta por um modelo de alta eficiência.\r\nFrigoríficos com compressores de velocidade variável ajustam o desempenho de refrigeração consoante a necessidade, reduzindo significativamente o consumo de energia enquanto mantêm condições de armazenamento ideais.\r\n";
                refringtxt2.text = "Frigorífico";
                refrigeratorpop.text = "Agendar Frigorífico";
                washingpop.text = "Agendar Máquina de Lavar Roupa";
                evchargerpop.text = "Agendar Carregador de Veículo Elétrico";
                acunitpop.text = "Agendar Unidade de Ar Condicionado";
                dishwasherpop.text = "Agendar Máquina de Lavar Loiça";
                finishresultspop.text = "Concluir e Mostrar Resultados";
                break;

            case "ES":
                wash1.text = "Resultado de la elección del horario";
                wash2.text = "Rutina A: muy bien, has decidido usar la lavadora cuando la tarifa eléctrica es más baja.";
                wash3.text = "Rutina A: ahorro del 60 %.\r\nRutina B: ahorro del 100 %.\r\nRutina C: 6,24 € al mes.\r\n";
                wash4.text = "Costes/ahorros mensuales de la lavadora";
                wash5.text = "CERRAR";
                washtwo1.text = "Resultado de la elección del horario";
                washtwo2.text = "Rutina B: excelente elección, usted decide utilizar la lavadora cuando la producción solar está en su punto álgido. Su lavadora solo utilizará energía solar para lavar su ropa.";
                washtwo3.text = "Rutina A: ahorro del 60 %.\r\nRutina B: ahorro del 100 %.\r\nRutina C: 6,24 € al mes.\r\n";
                washtwo4.text = "Costes/ahorros mensuales de la lavadora";
                washtwo5.text = "CERRAR";
                washtree1.text = "Resultado de la elección del horario";
                washtree2.text = "Rutina C: lo sentimos, pero esta no es la mejor opción. Esta rutina utiliza la lavadora cuando la tarifa eléctrica es más alta que en las rutinas A o B.";
                washtree3.text = "Rutina A: ahorro del 60 %.\r\nRutina B: ahorro del 100 %.\r\nRutina C: 6,24 € al mes.\r\n";
                washtree4.text = "Costes/ahorros mensuales de la lavadora";
                washtree5.text = "CERRAR";
                washingbutton1t1.text = "Hora de inicio: 06:00 | Hora de finalización: 07:30";
                washingbutton1t2.text = "Rutina A: Operación matutina temprana";
                washingbutton2t1.text = "Hora de inicio: 14:30 | Hora de finalización: 16:00";
                washingbutton2t2.text = "Rutina B: Franja horaria de menor consumo al mediodía";
                washingbutton3t1.text = "Routine C: Funcionamento Tardio";
                washingbutton3t2.text = "Hora de inicio: 20:00 | Hora de finalización: 22:00";
                washingtxt1.text = "La lavadora es un electrodoméstico flexible que se puede programar para funcionar fuera de los periodos de tarifa eléctrica máxima. Al trasladar las cargas de ropa a horas de menor consumo, se reduce la demanda de energía cuando la red está sometida a una gran presión, como durante las tardes muy calurosas de verano. Esto no solo ayuda a reducir las facturas de electricidad, sino que también contribuye a un sistema energético más equilibrado y sostenible. Sin embargo, es importante asegurarse de que los horarios programados se ajusten a las rutinas domésticas para evitar inconvenientes.";
                washingtxt2.text = "Horario de la lavadora";

                dish1.text = "Resultado de la elección del horario";
                dish2.text = "Rutina A: muy bien, has decidido usar el lavavajillas cuando la tarifa eléctrica es más baja.";
                dish3.text = "Rutina A: ahorro del 60 %.\r\nRutina B: ahorro del 100 %.\r\nRutina C: 8,32 € al mes.\r\n";
                dish4.text = "Costes/ahorro mensual del lavavajillas";
                dish5.text = "CERRAR";
                dishtwo1.text = "Resultado de la elección del horario";
                dishtwo2.text = "Rutina B: excelente elección, usted decide utilizar el lavavajillas cuando la producción solar está en su punto álgido. Su máquina solo utilizará energía solar para lavar los platos.";
                dishtwo3.text = "Rutina A: ahorro del 60 %.\r\nRutina B: ahorro del 100 %.\r\nRutina C: 8,32 € al mes.\r\n";
                dishtwo4.text = "Costes/ahorro mensual del lavavajillas";
                dishtwo5.text = "CERRAR";
                dishtree1.text = "Resultado de la elección del horario";
                dishtree2.text = "Rutina C: lo sentimos, pero esta no es la mejor opción. Esta rutina utiliza el lavavajillas cuando la tarifa eléctrica es más alta que en las rutinas A o B.";
                dishtree3.text = "Rutina A: ahorro del 60 %.\r\nRutina B: ahorro del 100 %.\r\nRutina C: 8,32 € al mes.\r\n";
                dishtree4.text = "Costes/ahorro mensual del lavavajillas";
                dishtree5.text = "CERRAR";
                dishingbutton1t1.text = "Hora de inicio: 06:00 | Hora de finalización: 07:30";
                dishingbutton1t2.text = "Rutina A: Empezar temprano por la mañana";
                dishingbutton2t1.text = "Hora de inicio: 14:30 | Hora de finalización: 16:00";
                dishingbutton2t2.text = "Rutina B: Operación posterior al almuerzo";
                dishingbutton3t1.text = "Hora de inicio: 20:00 | Hora de finalización: 22:00";
                dishingbutton3t2.text = "Rutina C: Operación nocturna";
                dishingtxt1.text = "El lavavajillas es un electrodoméstico de alto consumo energético que ofrece un gran potencial para la flexibilidad de la demanda. Dado que el lavado de la vajilla no suele ser urgente, programar los ciclos durante los periodos de menor consumo eléctrico puede suponer un ahorro significativo de energía y costes. Las opciones de ciclo corto y inicio diferido mejoran aún más el rendimiento, al tiempo que adaptan el uso a los hábitos domésticos.";
                dishingtxt2.text = "Horario del lavavajillas";

                ac1.text = "Resultado de la elección del horario";
                ac2.text = "Rutina A: muy bien, has decidido utilizar la bomba de calor cuando la tarifa eléctrica es más baja.";
                ac3.text = "Rutina A: 55 % de ahorro.\r\nRutina B: 20,8 € al mes.\r\nRutina C: 55 % de ahorro.\r\n";
                ac4.text = "Costes/ahorro mensual de la bomba de calor aire-aire";
                ac5.text = "CERRAR";
                actwo1.text = "Resultado de la elección del horario";
                acwo2.text = "";
                actwo3.text = "Rutina A: 55 % de ahorro.\r\nRutina B: 20,8 € al mes.\r\nRutina C: 55 % de ahorro.\r\n";
                actwo4.text = "Costes/ahorro mensual de la bomba de calor aire-aire";
                actwo5.text = "CERRAR";
                actree1.text = "Resultado de la elección del horario";
                actree2.text = "";
                actree3.text = "Rutina A: 55 % de ahorro.\r\nRutina B: 20,8 € al mes.\r\nRutina C: 55 % de ahorro.\r\n";
                actree4.text = "Costes/ahorro mensual de la bomba de calor aire-aire";
                actree5.text = "CERRAR";
                acingbutton1t1.text = "Hora de inicio: 05:00 | Hora de finalización: 07:00";
                acingbutton1t2.text = "Rutina A: Preenfriamiento con tarifa baja";
                acingbutton2t1.text = "Hora de inicio: 11:00 | Hora de finalización: 13:00";
                acingbutton2t2.text = "Rutina B: Operación limitada en horas pico";
                acingbutton3t1.text = "Rutina C: Refrigeración nocturna";
                acingbutton3t2.text = "Hora de inicio: 22:00 | Hora de finalización: 24:00";
                acingtxt1.text = "El sistema de aire acondicionado es uno de los electrodomésticos que más energía consume en el hogar, especialmente durante los días muy calurosos de verano. Una programación eficiente de la unidad de aire acondicionado interior puede reducir significativamente los costes energéticos y evitar la sobrecarga de la red durante las horas de mayor demanda. Preenfriar la casa antes de los periodos de mayor consumo y permitir que la temperatura suba ligeramente durante los intervalos de tarifa alta ayuda a mantener el confort y a reducir el consumo de energía.";
                acingtxt2.text = "A.C. Programación de la unidad interior";

                ev1.text = "Resultado de la elección del horario";
                ev2.text = "Rutina A: muy bien, has decidido utilizar el cargador para V.E. cuando la tarifa eléctrica es más baja.";
                ev3.text = "Rutina A: ahorro del 58 %\r\nRutina B: 93,6 € al mes\r\nRutina C: ahorro del 58 %\r\n";
                ev4.text = "Costes/ahorros mensuales del vehículo eléctrico";
                ev5.text = "CERRAR";
                evtwo1.text = "Resultado de la elección del horario";
                evwo2.text = "Rutina B: lo sentimos, pero esta no es la mejor opción. Esta rutina utiliza el cargador para V.E. cuando la tarifa eléctrica es más alta que en las rutinas A o C.";
                evtwo3.text = "Rutina A: ahorro del 58 %\r\nRutina B: 93,6 € al mes\r\nRutina C: ahorro del 58 %\r\n";
                evtwo4.text = "Costes/ahorros mensuales del vehículo eléctrico";
                evtwo5.text = "CERRAR";
                evtree1.text = "Resultado de la elección del horario";
                evtree2.text = "Rutina C: muy bien, has decidido utilizar el cargador para V.E. eléctrico cuando la tarifa eléctrica es más baja.";
                evtree3.text = "Rutina A: ahorro del 58 %\r\nRutina B: 93,6 € al mes\r\nRutina C: ahorro del 58 %\r\n";
                evtree4.text = "Costes/ahorros mensuales del vehículo eléctrico";
                evtree5.text = "CERRAR";
                evingbutton1t1.text = "Hora de inicio: 00:00 | Hora de finalización: 07:00";
                evingbutton1t2.text = "Rutina A: Carga durante la noche";
                evingbutton2t1.text = "Hora de inicio: 09:00 | Hora de finalización: 13:00";
                evingbutton2t2.text = "Rutina B: Carga durante la mañana";
                evingbutton3t1.text = "Hora de inicio: 22:00 | Hora de finalización: 00:00";
                evingbutton3t2.text = "Rutina C: Carga nocturna";
                evingtxt1.text = "El cargador de vehículos eléctricos es una fuente importante de demanda energética doméstica, especialmente por las tardes. La programación inteligente de la recarga de vehículos eléctricos puede reducir los costes energéticos y aliviar la presión sobre la red durante las horas punta. Recargar durante las horas valle, cuando los precios son más bajos y la demanda es menor, ayuda a mantener la movilidad al tiempo que se optimiza el uso de la energía y se favorece la estabilidad de la red.";
                evingtxt2.text = "Horario del cargador de vehículos eléctricos";

                refringtxt1.text = "El frigorífico funciona continuamente para conservar los alimentos, lo que lo convierte en uno de los pocos electrodomésticos que no se pueden programar fácilmente. \r\n\r\nEn lugar de intentar gestionar su funcionamiento manualmente, la mejor forma de ahorrar energía es elegir un modelo de alta eficiencia. ~\r\n\r\nLos frigoríficos con compresores de velocidad variable ajustan el rendimiento de refrigeración en función de las necesidades, lo que reduce significativamente el consumo de energía y mantiene unas condiciones de almacenamiento óptimas.\r\n";
                refringtxt2.text = "Frigorífico";
                refrigeratorpop.text = "Programación del frigorífico";
                washingpop.text = "Programación de la lavadora";
                evchargerpop.text = "Programación del cargador de vehículos electricos";
                acunitpop.text = "Programación de la unidad de aire acondicionado";
                dishwasherpop.text = "Programacion del lavavajillas";
                finishresultspop.text = "Finalizar y mostrar los resultados";
                break;

            case "DE":
                wash1.text = "Ergebnis der Zeitplan-Auswahl";
                wash2.text = "Routine A – Gut gemacht! Sie haben die Waschmaschine zu Zeiten niedriger Stromtarife genutzt.";
                wash3.text = "Routine A – 60% Ersparnis\r\nRoutine B – 100% Ersparnis\r\nRoutine C – 6,24€/Monat\r\n";
                wash4.text = "Kosten/Einsparungen der Waschmaschine pro Monat";
                wash5.text = "Schließen";
                washtwo1.text = "Ergebnis der Zeitplan-Auswahl";
                washtwo2.text = "Routine B – Ausgezeichnete Wahl! Sie haben die Waschmaschine dann genutzt, wenn die Solarproduktion am höchsten ist. Ihre Maschine verwendet ausschließlich Solarstrom zum Waschen.";
                washtwo3.text = "Routine A – 60% Ersparnis\r\nRoutine B – 100% Ersparnis\r\nRoutine C – 6,24€/Monat\r\n";
                washtwo4.text = "Kosten/Einsparungen der Waschmaschine pro Monat";
                washtwo5.text = "Schließen";
                washtree1.text = "Ergebnis der Zeitplan-Auswahl";
                washtree2.text = "Routine C – Leider keine optimale Wahl. Bei dieser Routine wurde die Waschmaschine zu Zeiten genutzt, in denen der Stromtarif höher war als bei Routine A oder B.";
                washtree3.text = "Routine A – 60% Ersparnis\r\nRoutine B – 100% Ersparnis\r\nRoutine C – 6,24€/Monat\r\n";
                washtree4.text = "Kosten/Einsparungen der Waschmaschine pro Monat";
                washtree5.text = "Schließen";
                washingbutton1t1.text = "Start: 06:00 Uhr | Ende: 07:30 Uhr";
                washingbutton1t2.text = "Routine A: Betrieb am frühen Morgen";
                washingbutton2t1.text = "Start: 14:30 Uhr | Ende: 16:00 Uhr";
                washingbutton2t2.text = "Routine B: Mittags, während der Solar-Hochproduktion";
                washingbutton3t1.text = "Startzeit: 20:00 | Endzeit: 22:00";
                washingbutton3t2.text = "Routine C: Spätabendbetrieb";
                washingtxt1.text = "Die Waschmaschine ist ein flexibles Gerät, dessen Betrieb so geplant werden kann, dass sie außerhalb der Spitzenzeiten der Stromtarife läuft. Durch das Verlegen der Waschzyklen in Zeiten niedriger Stromnachfrage wird die Belastung des Netzes reduziert, beispielsweise an heißen Sommernachmittagen. Dies senkt nicht nur die Stromkosten, sondern unterstützt auch ein ausgeglicheneres und nachhaltigeres Energiesystem. Wichtig ist jedoch, dass die geplanten Zeiten mit den Haushaltsroutinen abgestimmt werden, um Unannehmlichkeiten zu vermeiden.";
                washingtxt2.text = "Waschmaschinen-Zeitplan";

                dish1.text = "Ergebnis der Zeitplan-Auswahl";
                dish2.text = "Routine A – Gut gemacht! Sie haben die Geschirrspülmaschine zu Zeiten niedriger Stromtarife genutzt.";
                dish3.text = "Routine A – 60% Ersparnis\r\nRoutine B – 100% Ersparnis\r\nRoutine C – 8,32€/Monat\r\n";
                dish4.text = "Kosten/Einsparungen der Geschirrspülmaschine pro Monat";
                dish5.text = "Schließen";
                dishtwo1.text = "Ergebnis der Zeitplan-Auswahl";
                dishtwo2.text = "Routine B – Ausgezeichnete Wahl! Sie haben die Geschirrspülmaschine dann genutzt, wenn die Solarproduktion am höchsten ist. Ihre Maschine verwendet ausschließlich Solarstrom zum Spülen.";
                dishtwo3.text = "Routine A – 60% Ersparnis\r\nRoutine B – 100% Ersparnis\r\nRoutine C – 8,32€/Monat\r\n";
                dishtwo4.text = "Kosten/Einsparungen der Geschirrspülmaschine pro Monat";
                dishtwo5.text = "Schließen";
                dishtree1.text = "Ergebnis der Zeitplan-Auswahl";
                dishtree2.text = "Routine C – Leider keine optimale Wahl. Bei dieser Routine wurde die Geschirrspülmaschine zu Zeiten genutzt, in denen der Stromtarif höher war als bei Routine A oder B.";
                dishtree3.text = "Routine A – 60% Ersparnis\r\nRoutine B – 100% Ersparnis\r\nRoutine C – 8,32€/Monat\r\n";
                dishtree4.text = "Kosten/Einsparungen der Geschirrspülmaschine pro Monat";
                dishtree5.text = "Schließen";
                dishingbutton1t1.text = "Start: 06:00 Uhr | Ende: 07:30 Uhr";
                dishingbutton1t2.text = "Routine A: Betrieb am frühen Morgen";
                dishingbutton2t1.text = "Start: 14:30 Uhr | Ende: 16:00 Uhr";
                dishingbutton2t2.text = "Routine B: Betrieb nach dem Mittagessen";
                dishingbutton3t1.text = "Start: 20:00 Uhr | Ende: 22:00 Uhr";
                dishingbutton3t2.text = "Routine C: Betrieb in der Nacht";
                dishingtxt1.text = "Die Geschirrspülmaschine ist ein energieintensives Gerät mit großem Potenzial für nachfrageorientierte Flexibilität. Da das Spülen in der Regel nicht zeitkritisch ist, kann die Planung der Spülzyklen außerhalb der Spitzenzeiten zu erheblichen Energie- und Kosteneinsparungen führen. Kurzprogramme und die Funktion für verzögerten Start verbessern die Effizienz zusätzlich und passen den Betrieb an die Haushaltsgewohnheiten an.";
                dishingtxt2.text = "Geschirrspüler-Zeitplan";

                ac1.text = "Ergebnis der Zeitplan-Auswahl";
                ac2.text = "Routine A – Gut gemacht! Sie haben die Wärmepumpe zu Zeiten niedriger Stromtarife genutzt.";
                ac3.text = "Routine A – 55% Ersparnis\r\nRoutine B – 20,8€/Monat\r\nRoutine C –  55% Ersparnis\r\n";
                ac4.text = "Kosten/Einsparungen der Luft-Luft-Wärmepumpe pro Monat";
                ac5.text = "Schließen";
                actwo1.text = "Ergebnis der Zeitplan-Auswahl";
                acwo2.text = "Routine B – Leider keine optimale Wahl. Diese Routine nutzt die Wärmepumpe, wenn der Stromtarif höher ist als bei Routine A oder C.";
                actwo3.text = "Routine A – 55% Ersparnis\r\nRoutine B – 20,8€/Monat\r\nRoutine C –  55% Ersparnis\r\n";
                actwo4.text = "Kosten/Einsparungen der Luft-Luft-Wärmepumpe pro Monat";
                actwo5.text = "Schließen";
                actree1.text = "Ergebnis der Zeitplan-Auswahl";
                actree2.text = "Routine C – Gut gemacht! Sie haben die Wärmepumpe zu Zeiten niedriger Stromtarife genutzt.";
                actree3.text = "Routine A – 55% Ersparnis\r\nRoutine B – 20,8€/Monat\r\nRoutine C –  55% Ersparnis\r\n";
                actree4.text = "Kosten/Einsparungen der Luft-Luft-Wärmepumpe pro Monat";
                actree5.text = "Schließen";
                acingbutton1t1.text = "Start: 05:00 Uhr | Ende: 07:00 Uhr";
                acingbutton1t2.text = "Routine A: Vorkühlung bei niedrigem Tarif";
                acingbutton2t1.text = "Start: 11:00 Uhr | Ende: 13:00 Uhr";
                acingbutton2t2.text = "Routine B: Eingeschränkter Betrieb während der Spitzenzeiten";
                acingbutton3t1.text = "Startzeit: 22:00 | Endzeit: 24:00";
                acingbutton3t2.text = "Routine C: Abendkühlung";
                acingtxt1.text = "Die Klimaanlage ist eines der energieintensivsten Geräte im Haushalt, insbesondere an sehr heißen Sommertagen. Eine effiziente Planung der Innenraum-Klimaanlage kann die Energiekosten deutlich senken und eine Überlastung des Stromnetzes während der Spitzenlastzeiten verhindern. Durch das Vorkühlen des Hauses vor den Spitzenzeiten und ein leichtes Ansteigen der Temperatur während Hochpreisintervallen wird der Komfort erhalten und gleichzeitig der Energieverbrauch reduziert.";
                acingtxt2.text = "Zeitplan der Innenraum-Klimaanlage";

                ev1.text = "Ergebnis der Zeitplan-Auswahl";
                ev2.text = "Routine A – Gut gemacht! Sie haben das E-Auto-Ladegerät zu Zeiten niedriger Stromtarife genutzt.";
                ev3.text = "Routine A – 58 % Ersparnis\r\nRoutine B – 93,6 €/Monat\r\nRoutine C – 58 % Ersparnis\r\n";
                ev4.text = "Kosten/Einsparungen des Elektrofahrzeugs pro Monat";
                ev5.text = "Schließen";
                evtwo1.text = "Ergebnis der Zeitplan-Auswahl";
                evwo2.text = "Routine B – Leider keine optimale Wahl. Diese Routine nutzt das E-Auto-Ladegerät, wenn der Stromtarif höher ist als bei Routine A oder C.";
                evtwo3.text = "Routine A – 58 % Ersparnis\r\nRoutine B – 93,6 €/Monat\r\nRoutine C – 58 % Ersparnis\r\n";
                evtwo4.text = "Kosten/Einsparungen des Elektrofahrzeugs pro Monat";
                evtwo5.text = "Schließen";
                evtree1.text = "Ergebnis der Zeitplan-Auswahl";
                evtree2.text = "Routine C – Gut gemacht! Sie haben das E-Auto-Ladegerät zu Zeiten niedriger Stromtarife genutzt.";
                evtree3.text = "Routine A – 58 % Ersparnis\r\nRoutine B – 93,6 €/Monat\r\nRoutine C – 58 % Ersparnis\r\n";
                evtree4.text = "Kosten/Einsparungen des Elektrofahrzeugs pro Monat";
                evtree5.text = "Schließen";
                evingbutton1t1.text = "Start: 00:00 Uhr | Ende: 07:00 Uhr";
                evingbutton1t2.text = "Routine A: Laden während der Nacht";
                evingbutton2t1.text = "Start: 09:00 Uhr | Ende: 13:00 Uhr";
                evingbutton2t2.text = "Routine B: Laden am Morgen";
                evingbutton3t1.text = "Start: 22:00 Uhr | Ende: 00:00 Uhr";
                evingbutton3t2.text = "Routine C: Laden in den späten Stunden";
                evingtxt1.text = "Die Ladestation für Elektrofahrzeuge ist eine der größten Energieverbraucher im Haushalt, besonders abends. Eine intelligente Planung des E-Auto-Ladens kann die Energiekosten senken und die Netzbelastung während Spitzenzeiten reduzieren. Das Laden zu Zeiten niedriger Nachfrage – wenn die Preise geringer sind und die Netzlast reduziert ist – hilft, die Mobilität zu erhalten, den Energieverbrauch zu optimieren und die Netzstabilität zu unterstützen.";
                evingtxt2.text = "Ladestation-Zeitplan";

                refringtxt1.text = "Der Kühlschrank läuft kontinuierlich, um Lebensmittel zu konservieren, und gehört damit zu den wenigen Geräten, die nicht einfach geplant werden können.\r\n\r\nAnstatt zu versuchen, den Betrieb manuell zu steuern, lassen sich Energieeinsparungen am besten durch die Wahl eines hocheffizienten Modells erzielen.\r\n\r\nKühlschränke mit variabler Kompressorleistung passen die Kühlleistung nach Bedarf an, reduzieren den Energieverbrauch erheblich und sorgen gleichzeitig für optimale Lagerbedingungen.\r\n";
                refringtxt2.text = "Kühlschrank";
                refrigeratorpop.text = "Kühlschrank planen";
                washingpop.text = "Waschmaschine planen";
                evchargerpop.text = "Ladestation planen";
                acunitpop.text = "Klimaanlage planen";
                dishwasherpop.text = "Geschirrspüler planen";
                finishresultspop.text = "Beenden und Ergebnisse anzeigen";
                break;

            case "SK":
                wash1.text = "Výsledok výberu programu";
                wash2.text = "Rutina A – Výborne, rozhodli ste sa používať práčku v čase, keď je tarifa za elektrinu nízka.";
                wash3.text = "Rutina A – 60 % úspora\r\nRutina B – 100 % úspora\r\nRutina C – 6,24 €/mesiac\r\n";
                wash4.text = "Náklady/úspory pri používaní práčky za mesiac";
                wash5.text = "ZATVORIŤ";
                washtwo1.text = "Výsledok výberu programu";
                washtwo2.text = "Rutina B – Výborná voľba, rozhodli ste sa používať práčku v čase, keď je produkcia solárnej energie najvyššia. Vaša práčka bude na pranie bielizne používať výlučne solárnu energiu.";
                washtwo3.text = "Rutina A – 60 % úspora\r\nRutina B – 100 % úspora\r\nRutina C – 6,24 €/mesiac\r\n";
                washtwo4.text = "Náklady/úspory pri používaní práčky za mesiac";
                washtwo5.text = "ZATVORIŤ";
                washtree1.text = "Výsledok výberu programu";
                washtree2.text = "Rutina C – Bohužiaľ, toto nie je najlepšia voľba. Táto rutina používa práčku v čase, keď je tarifa za elektrinu vyššia než v rutinách A alebo B.";
                washtree3.text = "Rutina A – 60 % úspora\r\nRutina B – 100 % úspora\r\nRutina C – 6,24 €/mesiac\r\n";
                washtree4.text = "Náklady/úspory pri používaní práčky za mesiac";
                washtree5.text = "ZATVORIŤ";
                washingbutton1t1.text = "Čas začatia: 06:00 | Čas ukončenia: 07:30";
                washingbutton1t2.text = "Rutina A: Prevádzka skoro ráno";
                washingbutton2t1.text = "Čas začatia: 14:30 | Čas ukončenia: 16:00";
                washingbutton2t2.text = "Rutina B: Poludňajší časový interval mimo špičky";
                washingbutton3t1.text = "Čas začiatku: 20:00 | Čas ukončenia: 22:00";
                washingbutton3t2.text = "Rutina C: Neskorá večerná prevádzka";
                washingtxt1.text = "Práčka je flexibilný spotrebič, ktorého prevádzku je možné naplánovať mimo časov s najvyššou tarifnou sadzbou za elektrinu. Presunutím prania bielizne na hodiny mimo špičky sa znižuje dopyt po energii v čase, keď je sieť pod tlakom, napríklad počas veľmi horúcich letných popoludní. To nielen pomáha znižovať účty za elektrinu, ale podporuje aj vyváženejší a udržateľnejší energetický systém. Je však dôležité zabezpečiť, aby naplánované časy zodpovedali domácim zvyklostiam, aby sa predišlo nepríjemnostiam.";
                washingtxt2.text = "Plán prevádzky práčky";

                dish1.text = "Výsledok výberu programu";
                dish2.text = "Rutina A – Výborne, rozhodli ste sa používať umývačku riadu v čase, keď je tarifa za elektrinu nízka.";
                dish3.text = "Rutina A – 60 % úspora\r\nRutina B – 100 % úspora\r\nRutina C – 8,32 €/mesiac\r\n";
                dish4.text = "Náklady/úspory na umývačku riadu za mesiac";
                dish5.text = "ZATVORIŤ";
                dishtwo1.text = "Výsledok výberu programu";
                dishtwo2.text = "Rutina B – Výborná voľba, rozhodli ste sa používať umývačku riadu v čase, keď je produkcia solárnej energie najvyššia. Vaša umývačka bude na umývanie riadu používať výlučne solárnu energiu.";
                dishtwo3.text = "Rutina A – 60 % úspora\r\nRutina B – 100 % úspora\r\nRutina C – 8,32 €/mesiac\r\n";
                dishtwo4.text = "Náklady/úspory na umývačku riadu za mesiac";
                dishtwo5.text = "ZATVORIŤ";
                dishtree1.text = "Výsledok výberu programu";
                dishtree2.text = "Rutina C – Bohužiaľ, toto nie je najlepšia voľba. Táto rutina používa umývačku riadu v čase, keď je tarifa za elektrinu vyššia než v rutinách A alebo B.";
                dishtree3.text = "Rutina A – 60 % úspora\r\nRutina B – 100 % úspora\r\nRutina C – 8,32 €/mesiac\r\n";
                dishtree4.text = "Náklady/úspory na umývačku riadu za mesiac";
                dishtree5.text = "ZATVORIŤ";
                dishingbutton1t1.text = "Čas začatia: 06:00 | Čas ukončenia: 07:30";
                dishingbutton1t2.text = "Rutina A: Začiatok skoro ráno";
                dishingbutton2t1.text = "Čas začatia: 14:30 | Čas ukončenia: 16:00";
                dishingbutton2t2.text = "Rutina B: Prevádzka poobede";
                dishingbutton3t1.text = "Čas začatia: 20:00 | Čas ukončenia: 22:00";
                dishingbutton3t2.text = "Rutina C: Prevádzka v noci";
                dishingtxt1.text = "Umývačka riadu je spotrebič s vysokou spotrebou energie, ktorý ponúka veľký potenciál pre flexibilitu dopytu. Keďže umývanie riadu zvyčajne nie je citlivé na čas, naplánovanie cyklov mimo špičky môže viesť k významným úsporám energie a nákladov. Možnosti krátkeho cyklu a odloženého štartu ďalej zlepšujú výkon a zároveň prispôsobujú používanie zvykom v domácnosti.";
                dishingtxt2.text = "Plán prevázky umývačky riadu";

                ac1.text = "Výsledok výberu programu";
                ac2.text = "Rutina A – Výborne, rozhodli ste sa používať tepelné čerpadlo v čase, keď je tarifa za elektrinu nízka.";
                ac3.text = "Rutina A – 55 % úspora\r\nRutina B – 20,8 €/mesiac\r\nRežim C – 55 % úspora\r\n";
                ac4.text = "Náklady/úspory pri tepelnom čerpadle A/A za mesiac";
                ac5.text = "ZATVORIŤ";
                actwo1.text = "Výsledok výberu programu";
                acwo2.text = "Rutina B – Bohužiaľ, toto nie je najlepšia voľba. Táto rutina využíva tepelné čerpadlo v čase, keď je tarifa za elektrinu vyššia ako v rutinách A alebo C.";
                actwo3.text = "Rutina A – 55 % úspora\r\nRutina B – 20,8 €/mesiac\r\nRežim C – 55 % úspora\r\n";
                actwo4.text = "Náklady/úspory pri tepelnom čerpadle A/A za mesiac";
                actwo5.text = "ZATVORIŤ";
                actree1.text = "Výsledok výberu programu";
                actree2.text = "Rutina C – Výborne, rozhodli ste sa používať tepelné čerpadlo, keď je tarifa za elektrinu nízka.";
                actree3.text = "Rutina A – 55 % úspora\r\nRutina B – 20,8 €/mesiac\r\nRežim C – 55 % úspora\r\n";
                actree4.text = "Náklady/úspory pri tepelnom čerpadle A/A za mesiac";
                actree5.text = "ZATVORIŤ";
                acingbutton1t1.text = "Čas začatia: 05:00 | Čas ukončenia: 07:00";
                acingbutton1t2.text = "Rutina A: Predchladenie počas nízkej tarify";
                acingbutton2t1.text = "Čas začatia: 11:00 | Čas ukončenia: 13:00";
                acingbutton2t2.text = "Rutina B: Obmedzená prevádzka v hodinách počas špičky";
                acingbutton3t1.text = "Čas začiatku: 22:00 | Čas ukončenia: 24:00";
                acingbutton3t2.text = "Rutina C: Večerné chladenie";
                acingtxt1.text = "Klimatizačný systém patrí medzi energeticky najnáročnejšie zariadenia v domácnosti, najmä počas veľmi horúcich letných dní. Efektívne naplánovanie prevádzky vnútornej jednotky klimatizácie môže výrazne znížiť náklady na energiu a zabrániť preťaženiu siete počas hodín špičky. Predchladenie domu pred exponovaným časom špičky a umožnenie mierneho zvýšenia teploty počas intervalov s vysokou tarifou pomáha udržiavať komfort a zároveň znižovať spotrebu energie.";
                acingtxt2.text = "Plán prevádzky vnútornej jednotky klimatizácie";

                ev1.text = "Výsledok výberu programu";
                ev2.text = "Rutina A – Výborne, rozhodli ste sa používať nabíjačku elektrického vozidla v čase, keď je tarifa za elektrinu nízka.";
                ev3.text = "Rutina A – 58 % úspora\r\nRutina B – 93,6 €/mesiac\r\nRutina C – 58 % úspora\r\n";
                ev4.text = "Náklady/úspory na elektrické vozidlo za mesiac";
                ev5.text = "ZATVORIŤ";
                evtwo1.text = "Výsledok výberu programu";
                evwo2.text = "Rutina B – Bohužiaľ, toto nie je najlepšia voľba. Táto rutina používa nabíjačku EV v čase, keď je tarifa za elektrinu vyššia ako v rutinách A alebo C.";
                evtwo3.text = "Rutina A – 58 % úspora\r\nRutina B – 93,6 €/mesiac\r\nRutina C – 58 % úspora\r\n";
                evtwo4.text = "Náklady/úspory na elektrické vozidlo za mesiac";
                evtwo5.text = "ZATVORIŤ";
                evtree1.text = "Výsledok výberu programu";
                evtree2.text = "Rutina C – Výborne, rozhodli ste sa používať nabíjačku EV v čase, keď je tarifa za elektrinu nízka.";
                evtree3.text = "Rutina A – 58 % úspora\r\nRutina B – 93,6 €/mesiac\r\nRutina C – 58 % úspora\r\n";
                evtree4.text = "Náklady/úspory na elektrické vozidlo za mesiac";
                evtree5.text = "ZATVORIŤ";
                evingbutton1t1.text = "Čas začatia: 00:00 | Čas ukončenia: 07:00";
                evingbutton1t2.text = "Rutina A: Nabíjanie počas noci";
                evingbutton2t1.text = "Čas začatia: 09:00 | Čas ukončenia: 13:00";
                evingbutton2t2.text = "Rutina B: Ranné nabíjanie";
                evingbutton3t1.text = "Čas začatia: 22:00 | Koniec: 00:00";
                evingbutton3t2.text = "Rutina C: Večerné nabíjanie";
                evingtxt1.text = "Nabíjačka elektrických vozidiel je hlavným zdrojom spotreby energie v domácnosti, najmä vo večerných hodinách. Smart plánovanie nabíjania elektrických vozidiel môže znížiť náklady na energiu a zmierniť zaťaženie siete počas špičiek. Nabíjanie mimo špičiek, keď sú ceny nižšie a dopyt je menší, pomáha udržiavať mobilitu vozidla a zároveň optimalizovať spotrebu energie a podporovať stabilitu siete.";
                evingtxt2.text = "Plán nabíjania elektrického vozidla";

                refringtxt1.text = "Chladnička je v nepretržitej prevádzke, aby uchovala kvalitu potravín, čo z nej robí jeden z mála spotrebičov, ktoré nie je možné ľahko naplánovať. \r\n\r\nNamiesto toho, aby ste sa snažili riadiť jej prevádzku manuálne, najlepšie ušetríte energiu výberom vysoko účinného modelu. ~\r\n\r\nChladničky s kompresormi s premenlivou rýchlosťou prispôsobujú chladiaci výkon podľa potreby, čím výrazne znižujú spotrebu energie a zároveň udržiavajú optimálne podmienky skladovania.\r\n";
                refringtxt2.text = "Chladnička";
                refrigeratorpop.text = "Naplánujte prevádzku chladničky";
                washingpop.text = "Naplánujte prevádzku práčky";
                evchargerpop.text = "Naplánujte prevádzku nabíjačky EV";
                acunitpop.text = "Naplánujte prevádzku klimatizačnej jednotky";
                dishwasherpop.text = "Naplánujte prevádzku umývačky riadu";
                finishresultspop.text = "Dokončiť a zobraziť výsledky";
                break;

       
        }

        ApplyLanguage();
        StartDialogue();

        // Set up tag to panel mapping
        tagToPanel = new Dictionary<string, GameObject>
        {
            { "infoac", infoacPanel },
            { "infowash", infowashPanel },
            { "infocharg", infochargPanel },
            { "inforefri", inforefriPanel },
            { "infodish", infodishPanel }
        };

        foreach (var panel in tagToPanel.Values)
            panel.SetActive(false);
    }

    private void ApplyLanguage()
    {
        switch (LanguageSwap.Current)
        {
            case "PT": dialogues = dialogues_PT; break;
            case "ES": dialogues = dialogues_ES; break;
            case "DE": dialogues = dialogues_DE; break;
            case "SK": dialogues = dialogues_SK; break;
            default: dialogues = dialogues_EN; break;
        }
    }

    void Update()
    {
        if (!allowInfoInteraction) return;

        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.GetTouch(0).position);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                GameObject hitObj = hit.collider.gameObject;

                // Check if any parent has the "spawned" tag
                if (IsChildOfTag(hitObj.transform, "spawned") && tagToPanel.ContainsKey(hitObj.tag))
                {
                    HandleInfoSelection(hitObj);
                }
            }
        }

        // Allow keyboard skip for testing
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
            NextDialogue();
    }

    // Utility: check if obj is child (or grandchild, etc) of something tagged "spawned"
    private bool IsChildOfTag(Transform obj, string tag)
    {
        while (obj != null)
        {
            if (obj.CompareTag(tag))
                return true;
            obj = obj.parent;
        }
        return false;
    }

    private void HandleInfoSelection(GameObject selectedObj)
    {
        // Reset previous highlight
        if (currentlyHighlighted != null && currentlyHighlighted != selectedObj)
        {
            Renderer prevRenderer = currentlyHighlighted.GetComponent<Renderer>();
            if (prevRenderer != null)
                prevRenderer.material = defaultMaterial;
        }

        // Set selected to special
        Renderer renderer = selectedObj.GetComponent<Renderer>();
        if (renderer != null)
            renderer.material = specialMaterial;

        currentlyHighlighted = selectedObj;

        // Show only selected panel
        foreach (var panel in tagToPanel.Values)
            panel.SetActive(false);

        if (tagToPanel.TryGetValue(selectedObj.tag, out GameObject panelToShow))
            panelToShow.SetActive(true);
    }

    public void StartDialogue()
    {
        dialoguePanel.SetActive(true);
        currentDialogueIndex = 0;
        ShowDialogue(currentDialogueIndex);
    }

    private void ShowDialogue(int index)
    {
        if (dialogues == null || index < 0 || index >= dialogues.Length)
        {
            Debug.LogError("Invalid dialogue index");
            return;
        }

        if (nextButton != null)
        {
            //nextButton.interactable = false;
        }

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeText(dialogues[index]));
    }

    private IEnumerator TypeText(string text)
    {
        isTyping = true;
        dialogueText.text = "";

        string visibleText = "";
        string richTextTag = "";
        bool insideTag = false;

        foreach (char letter in text)
        {
            if (letter == '<')
            {
                insideTag = true;
                richTextTag += letter;
                continue;
            }
            else if (letter == '>')
            {
                insideTag = false;
                richTextTag += letter;
                visibleText += richTextTag;
                richTextTag = "";
                dialogueText.text = visibleText;
                yield return new WaitForSeconds(typingSpeed);
                continue;
            }

            if (insideTag)
            {
                richTextTag += letter;
            }
            else
            {
                visibleText += letter;
                dialogueText.text = visibleText;
                yield return new WaitForSeconds(typingSpeed);
            }
        }

        isTyping = false;

        if (nextButton != null)
            nextButton.interactable = true;

        OnDialogueDisplayed(currentDialogueIndex);
    }

    public void NextDialogue()
    {
        if (isTyping)
        {
            CompleteText();
            return;
        }

        currentDialogueIndex++;

        if (currentDialogueIndex >= dialogues.Length)
        {
            EndDialogue();
            return;
        }

        ShowDialogue(currentDialogueIndex);
    }

    private void CompleteText()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        dialogueText.text = dialogues[currentDialogueIndex];
        isTyping = false;

        if (nextButton != null)
            nextButton.interactable = true;

        OnDialogueDisplayed(currentDialogueIndex);
    }

    private void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        OnDialogueEnd();
    }

    protected virtual void OnDialogueDisplayed(int dialogueIndex)
    {
        Debug.Log($"Dialogue {dialogueIndex + 1} displayed.");

        // Enable interaction after Dialogue 1 (index 1 = second dialogue)
        if (dialogueIndex == 1)
        {
            allowInfoInteraction = true;
        }
    }

    protected virtual void OnDialogueEnd()
    {
        Debug.Log("Dialogue ended.");
    }
}
