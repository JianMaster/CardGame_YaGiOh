using System.Collections.Generic;
using System.Threading.Tasks;

public interface ISelectRequest
{
    int Count { get; }
    bool CanCancel { get; }
    void SetResult(int idx);
    void Cancel();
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

    public void SetResult(int idx)
    {
        _tcs.TrySetResult(_targets[idx]);
    }
}