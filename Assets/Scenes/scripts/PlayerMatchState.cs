using System;
using System.Collections.Generic;

public class PlayerMatchState
{
    private readonly Mark playerMark;
    private readonly BoardState playerBoardState;
    private int valueDefence;
    private StructureData currentStructure;
    private StructureData lastActivatedStructure;
    private readonly List <StructureData> structureDatas;

    public Mark PlayerMark {  get { return playerMark; } }
    public BoardState PlayerBoardState { get { return playerBoardState; } }
    public int ValueDefence { get { return valueDefence; } }
    public StructureData CurrentStructure { get { return currentStructure; } }
    public StructureData LastActivatedStructure { get { return lastActivatedStructure; } }
    public IReadOnlyList<StructureData> StructureDatas { get { return structureDatas; } }

    public PlayerMatchState(Mark mark, BoardState boardState, IReadOnlyList<StructureData> structureDatas)//конструктор для run time данных игрока
    {
        if (structureDatas == null) throw new ArgumentNullException(nameof(structureDatas), "Пришел null List.");
        if (structureDatas.Count == 0) throw new ArgumentException("Пришел пустой List.", nameof(structureDatas));
        foreach (var structureData in structureDatas)
        {
            if (structureData == null) throw new ArgumentException( "Пришел null элемент списка.", nameof(structureDatas));
        }
        if (boardState == null) throw new ArgumentNullException(nameof(boardState), "Пришла пустая доска.");
        if (mark == Mark.Empty) throw new ArgumentException("Пришел пустой Mark.", nameof(mark));
        playerMark = mark;
        playerBoardState = boardState;
        this.structureDatas = new List<StructureData>(structureDatas);
    }

    public void ChangeStructure(StructureData structureData)//смена структуры
    {
        if (structureData == null) throw new ArgumentNullException(nameof(structureData), "Пришла пустая структура.");
        if (!structureDatas.Contains(structureData)) throw new ArgumentException("Данной структуры нет в списке.", nameof(structureData));
        currentStructure = structureData;
    }

    public void SetDefence(int defence)//устанавливаем значение для защиты
    {
        if (defence < 0) throw new ArgumentOutOfRangeException(nameof(defence), "defence не может быть отрицательным.");
        valueDefence = defence;
    }

    public int CalculateDamageWithDefence(int damage)//считаем фактический урон с учетом всех эффектов
    {
        if (damage < 0) throw new ArgumentOutOfRangeException(nameof(damage), "Урон не может быть отрицательным.");
        if (valueDefence == 0) return damage;
        else if (damage == 0) return 0;
        else
        {
            damage -= valueDefence;
            valueDefence = 0;
            if (damage < 0) return 0;
            return damage;
        }
    }

    public void SetLastActivatedStructure(StructureData structureData)
    {
        if (structureData == null) throw new ArgumentNullException(nameof(structureData),"Пришел null структура.");
        lastActivatedStructure = structureData;
    }
}