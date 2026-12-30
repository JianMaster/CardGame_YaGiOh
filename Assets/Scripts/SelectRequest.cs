using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ISelectRequest
{
    int Count { get; }
    IReadOnlyList<T> GetTargets<T>();
    bool CanCancel { get; }
    void SetResult(int idx);
    void Cancel();
    int IndexOf(object target);
    object Pre(object cur);
    object Next(object cur);
}

public class SelectRequest<T> : ISelectRequest
{
    IReadOnlyList<T> _targets;
    bool _canCancel;
    TaskCompletionSource<T> _tcs;
    public SelectRequest(IReadOnlyList<T> targets, bool canCancel, TaskCompletionSource<T> tcs)
    {
        _targets = targets;
        _canCancel = canCancel;
        _tcs = tcs;
    }

    public int Count => _targets.Count;
    public bool CanCancel => _canCancel;

    public void Cancel()
    {
        _tcs.TrySetCanceled();
    }

    public IReadOnlyList<T1> GetTargets<T1>()
    {
        return _targets as IReadOnlyList<T1>;
    }

    public int IndexOf(object target)
    {
        for (int i = 0; i < _targets.Count; ++i)
        {
            if (_targets[i].Equals(target))
            {
                return i;
            }
        }
        return -1;
    }

    public object Next(object cur)
    {
        if (Count == 0) return null;
        return _targets[Math.Min(IndexOf(cur) + 1, Count - 1)];
    }

    public object Pre(object cur)
    {
        if (Count == 0) return null;
        return _targets[Math.Max(IndexOf(cur) - 1, 0)];
    }

    public void SetResult(int idx)
    {
        _tcs.TrySetResult(_targets[idx]);
    }
}