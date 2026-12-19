## Query side-effect rule

Keep query methods side-effect-free: they must only retrieve and return data, without recording metrics, logging, or otherwise changing observable state. Put timing and metric recording in the caller, a decorator, or another layer outside the query method.