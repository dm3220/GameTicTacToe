using System;
using System.Collections.Generic;

public class ResultObject
{
    private readonly bool coincidence;
    private readonly IReadOnlyList<int> indexFindStructure;
    public bool Coincidence { get { return coincidence; } }
    public IReadOnlyList<int> IndexFindStructure { get { return indexFindStructure; } }

    public ResultObject(bool coincidence, List <int> indexFindStructure)
    {
        if (indexFindStructure == null) throw new ArgumentNullException(nameof(indexFindStructure));
        if (coincidence == false && indexFindStructure.Count > 0) throw new ArgumentException("Нерпавильные значения результата! Расчет в дальнейшем невозможен!");
        if (coincidence == true && indexFindStructure.Count == 0) throw new ArgumentException("Нерпавильные значения результата! Расчет в дальнейшем невозможен!");
        this.coincidence = coincidence;
        this.indexFindStructure = new List<int>(indexFindStructure);
    }
}