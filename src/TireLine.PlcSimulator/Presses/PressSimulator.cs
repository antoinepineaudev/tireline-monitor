namespace TireLine.PlcSimulator.Presses;

/// <summary>
/// Simule une presse de cuisson. Le temps n'avance que par <see cref="Advance"/> :
/// le moteur ne dépend ni de l'horloge, ni d'OPC UA.
/// </summary>
public sealed class PressSimulator(string tireIdPrefix, PressSettings settings, Random random)
{
    // Constantes de temps, en secondes : plus elles sont grandes, plus la valeur évolue lentement.
    private const double HeatingTimeConstant = 4;
    private const double CoolingTimeConstant = 120;
    private const double PressureTimeConstant = 2;

    // Écart de température d'une cuisson défectueuse, en °C.
    private const double DefectTemperatureDrop = 10;

    private PressState _state = PressState.Idle;
    private double _timeInState;
    private int _faultCode = FaultCodes.None;

    private int _tireNumber;
    private string _tireId = string.Empty;
    private double _temperature = settings.AmbientTemperature;
    private double _pressure;
    private double _cycleTime;
    private int _goodCount;
    private int _rejectCount;

    // Déroulement du cycle en cours, tiré au sort à son démarrage.
    private double _targetTemperature;
    private double _cureDuration;
    private double? _faultTime;

    private double _wear;

    /// <summary>Valeurs actuelles de la presse, arrondies comme le ferait un capteur.</summary>
    public PressSnapshot Snapshot => new(
        _state,
        _faultCode,
        _tireId,
        Math.Round(_temperature, 1),
        Math.Round(_pressure, 1),
        Math.Round(_cycleTime, 1),
        _goodCount,
        _rejectCount);

    /// <summary>Fait avancer la presse. Un appel provoque au plus un changement d'état.</summary>
    public void Advance(TimeSpan elapsed)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(elapsed, TimeSpan.Zero);

        double seconds = elapsed.TotalSeconds;
        _timeInState += seconds;
        UpdateSensors(seconds);

        switch (_state)
        {
            case PressState.Idle when _timeInState >= settings.IdleSeconds:
                if (Occurs(settings.StopProbability))
                    Enter(PressState.Stopped);
                else
                    StartCycle();
                break;

            case PressState.Curing:
                _cycleTime = _timeInState;
                if (_timeInState >= _faultTime)
                    Fail();
                else if (_timeInState >= _cureDuration)
                    CompleteCycle();
                break;

            case PressState.Stopped when _timeInState >= settings.StopSeconds:
                StartCycle();
                break;

            case PressState.Faulted when _timeInState >= settings.RepairSeconds:
                Repair();
                break;
        }
    }

    private void StartCycle()
    {
        _tireNumber++;
        _tireId = $"{tireIdPrefix}-{_tireNumber:D5}";
        _cycleTime = 0;

        _targetTemperature = settings.CureTemperature + Jitter(1);
        if (Occurs(settings.RejectProbability))
            _targetTemperature -= DefectTemperatureDrop;

        double slowdown = 1 + settings.MaxWearSlowdown * _wear;
        _cureDuration = settings.CureSeconds * slowdown * (1 + Jitter(0.02));

        double faultProbability = settings.FaultProbability + settings.MaxWearFaultProbability * _wear;
        _faultTime = Occurs(faultProbability)
            ? _cureDuration * (0.2 + 0.6 * random.NextDouble())
            : null;

        Enter(PressState.Curing);
    }

    private void CompleteCycle()
    {
        if (_temperature >= settings.MinCureTemperature)
            _goodCount++;
        else
            _rejectCount++;

        _wear = Math.Min(1, _wear + settings.WearPerCycle);
        Enter(PressState.Idle);
    }

    private void Fail()
    {
        // La cuisson est interrompue : le pneu est perdu.
        _rejectCount++;
        _faultCode = FaultCodes.All[random.Next(FaultCodes.All.Count)];
        Enter(PressState.Faulted);
    }

    private void Repair()
    {
        _faultCode = FaultCodes.None;
        _wear = 0;
        Enter(PressState.Idle);
    }

    private void Enter(PressState state)
    {
        _state = state;
        _timeInState = 0;
    }

    private void UpdateSensors(double seconds)
    {
        bool curing = _state == PressState.Curing;

        _temperature = curing
            ? Approach(_temperature, _targetTemperature, HeatingTimeConstant, seconds)
            : Approach(_temperature, settings.AmbientTemperature, CoolingTimeConstant, seconds);

        _pressure = Approach(_pressure, curing ? settings.CurePressure : 0, PressureTimeConstant, seconds);
    }

    /// <summary>Rapproche une valeur de sa cible : vite au début, puis de plus en plus lentement.</summary>
    private static double Approach(double current, double target, double timeConstant, double seconds) =>
        target + (current - target) * Math.Exp(-seconds / timeConstant);

    private bool Occurs(double probability) => random.NextDouble() < probability;

    /// <summary>Tire un écart au hasard entre -amplitude et +amplitude.</summary>
    private double Jitter(double amplitude) => (random.NextDouble() * 2 - 1) * amplitude;
}