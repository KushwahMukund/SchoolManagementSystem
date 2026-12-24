import { useEffect, useState } from 'react';
import { useDispatch } from 'react-redux';
import api, { extractErrorMessage } from '../services/api';
import { showToast } from '../store/slices/toastSlice';

export default function BulkImportPage() {
  const dispatch = useDispatch();
  const [entities, setEntities] = useState([]);
  const [selectedKey, setSelectedKey] = useState('Teacher');
  const [file, setFile] = useState(null);
  const [loading, setLoading] = useState(true);
  const [uploading, setUploading] = useState(false);
  const [result, setResult] = useState(null);

  useEffect(() => {
    let active = true;
    api
      .get('/api/bulkimport/entities')
      .then((res) => {
        if (!active) return;
        const list = Array.isArray(res.data) ? res.data : [];
        setEntities(list);
        if (list.length > 0 && !list.some((item) => item.key === selectedKey)) {
          setSelectedKey(list[0].key);
        }
      })
      .catch((err) => {
        dispatch(showToast('error', extractErrorMessage(err, 'Failed to load bulk import modules.')));
      })
      .finally(() => {
        if (active) setLoading(false);
      });

    return () => {
      active = false;
    };
  }, [dispatch]);

  const selectedSpec = entities.find((item) => item.key === selectedKey) || null;

  const handleDownloadTemplate = async (format) => {
    try {
      const response = await api.get(`/api/bulkimport/template/${encodeURIComponent(selectedKey)}`, {
        params: { format },
        responseType: 'blob',
      });
      const url = window.URL.createObjectURL(new Blob([response.data]));
      const link = document.createElement('a');
      link.href = url;
      link.download = `${selectedKey}_Template.${format}`;
      document.body.appendChild(link);
      link.click();
      link.remove();
      window.URL.revokeObjectURL(url);
    } catch (err) {
      dispatch(showToast('error', extractErrorMessage(err, 'Failed to download template.')));
    }
  };

  const handleUpload = async (e) => {
    e.preventDefault();
    if (!file) {
      dispatch(showToast('error', 'Please choose an Excel (.xlsx) or CSV (.csv) file.'));
      return;
    }

    const formData = new FormData();
    formData.append('file', file);

    setUploading(true);
    setResult(null);
    try {
      const response = await api.post(`/api/bulkimport/${encodeURIComponent(selectedKey)}`, formData, {
        headers: { 'Content-Type': 'multipart/form-data' },
      });
      setResult(response.data);
      const inserted = response.data?.insertedCount ?? 0;
      const failed = response.data?.failedCount ?? 0;
      const skipped = response.data?.skippedCount ?? 0;
      dispatch(
        showToast(
          inserted > 0 ? 'success' : 'error',
          inserted > 0
            ? `Imported ${inserted}, skipped ${skipped}, failed ${failed}.`
            : `No records imported. Skipped: ${skipped}, Failed: ${failed}.`
        )
      );
    } catch (err) {
      dispatch(showToast('error', extractErrorMessage(err, 'Bulk import failed.')));
    } finally {
      setUploading(false);
    }
  };

  return (
    <div className="content-wrapper pt-4 px-4 pb-5">
      <div className="mb-3">
        <h3 className="mb-1">
          <i className="fas fa-file-import text-primary mr-2" />
          Bulk Import
          <span className="badge badge-danger ml-2" style={{ fontSize: '0.7rem', verticalAlign: 'middle' }}>
            Admin Only
          </span>
        </h3>
        <p className="text-muted mb-0">
          Upload Excel (<code>.xlsx</code>) or CSV (<code>.csv</code>) files to add teachers, students, subjects,
          classes, assignments, or timetable entries in bulk.
        </p>
      </div>

      {loading ? (
        <div className="card card-body text-center text-muted py-5">Loading bulk import modules...</div>
      ) : (
        <>
          <div className="row">
            <div className="col-lg-5 mb-4">
              <div className="card card-primary card-outline h-100">
                <div className="card-header">
                  <h5 className="card-title mb-0">
                    <i className="fas fa-upload mr-2" />
                    Upload Import File
                  </h5>
                </div>
                <div className="card-body">
                  <form onSubmit={handleUpload}>
                    <div className="form-group">
                      <label htmlFor="reactBulkEntity" className="font-weight-bold">
                        Select Module
                      </label>
                      <select
                        id="reactBulkEntity"
                        className="form-control"
                        value={selectedKey}
                        onChange={(e) => {
                          setSelectedKey(e.target.value);
                          setResult(null);
                        }}
                      >
                        {entities.map((spec) => (
                          <option key={spec.key} value={spec.key}>
                            {spec.displayName}
                          </option>
                        ))}
                      </select>
                    </div>

                    <div className="form-group">
                      <label htmlFor="reactBulkFile" className="font-weight-bold">
                        Excel or CSV File
                      </label>
                      <input
                        id="reactBulkFile"
                        type="file"
                        className="form-control"
                        accept=".xlsx,.csv"
                        style={{ height: 'auto' }}
                        onChange={(e) => setFile(e.target.files?.[0] || null)}
                        required
                      />
                      <small className="form-text text-muted">
                        Accepted formats: <code>.xlsx</code>, <code>.csv</code>. Max file size: 5 MB. Max 2,000 rows per
                        upload.
                      </small>
                    </div>

                    <button type="submit" className="btn btn-primary btn-block mt-3" disabled={uploading}>
                      <i className="fas fa-cloud-upload-alt mr-2" />
                      {uploading ? 'Importing...' : 'Import Now'}
                    </button>
                  </form>

                  <hr className="my-4" />
                  <div className="font-weight-bold mb-2">
                    <i className="fas fa-download mr-1" />
                    Download Sample Template
                  </div>
                  <div className="d-flex flex-wrap" style={{ gap: '8px' }}>
                    <button
                      type="button"
                      className="btn btn-outline-success btn-sm"
                      onClick={() => handleDownloadTemplate('xlsx')}
                    >
                      <i className="fas fa-file-excel mr-1" />
                      Excel Template (.xlsx)
                    </button>
                    <button
                      type="button"
                      className="btn btn-outline-info btn-sm"
                      onClick={() => handleDownloadTemplate('csv')}
                    >
                      <i className="fas fa-file-csv mr-1" />
                      CSV Template (.csv)
                    </button>
                  </div>
                </div>
              </div>
            </div>

            <div className="col-lg-7 mb-4">
              <div className="card card-info card-outline h-100">
                <div className="card-header">
                  <h5 className="card-title mb-0">
                    <i className="fas fa-columns mr-2" />
                    Template Columns — {selectedSpec?.displayName || ''}
                  </h5>
                </div>
                <div className="card-body">
                  <p className="text-muted mb-3">{selectedSpec?.description}</p>
                  <div className="d-flex flex-wrap mb-3" style={{ gap: '6px' }}>
                    {selectedSpec?.headers?.map((header) => {
                      const isReq = selectedSpec.requiredHeaders?.some(
                        (r) => r.toLowerCase() === header.toLowerCase()
                      );
                      return (
                        <span
                          key={header}
                          className={`badge ${isReq ? 'badge-primary' : 'badge-light border'} px-2 py-1`}
                        >
                          {header}
                          {isReq ? ' *' : ''}
                        </span>
                      );
                    })}
                  </div>
                  <div className="small text-muted mb-2">
                    <span className="badge badge-primary mr-1">Column *</span> Required &nbsp;&nbsp;
                    <span className="badge badge-light border mr-1">Column</span> Optional
                  </div>
                  <div className="alert alert-light border small mb-0">
                    {selectedSpec?.notes || 'Download the template above to see exact headers and sample values.'}
                  </div>
                </div>
              </div>
            </div>
          </div>

          {result && (
            <div className={`card card-outline ${result.failedCount > 0 ? 'card-warning' : 'card-success'}`}>
              <div className="card-header">
                <h5 className="card-title mb-0">
                  <i className="fas fa-clipboard-check mr-2" />
                  Import Summary — {result.entity} ({result.fileName})
                </h5>
              </div>
              <div className="card-body">
                <div className="row text-center mb-3">
                  <div className="col-6 col-md-3 mb-2">
                    <div className="p-3 rounded bg-light border">
                      <div className="h4 mb-0">{result.totalRows}</div>
                      <small className="text-muted">Total Rows</small>
                    </div>
                  </div>
                  <div className="col-6 col-md-3 mb-2">
                    <div className="p-3 rounded bg-success text-white">
                      <div className="h4 mb-0">{result.insertedCount}</div>
                      <small>Inserted</small>
                    </div>
                  </div>
                  <div className="col-6 col-md-3 mb-2">
                    <div className="p-3 rounded bg-warning text-dark">
                      <div className="h4 mb-0">{result.skippedCount}</div>
                      <small>Skipped (Duplicates)</small>
                    </div>
                  </div>
                  <div className="col-6 col-md-3 mb-2">
                    <div className="p-3 rounded bg-danger text-white">
                      <div className="h4 mb-0">{result.failedCount}</div>
                      <small>Failed</small>
                    </div>
                  </div>
                </div>

                {Array.isArray(result.errors) && result.errors.length > 0 && (
                  <>
                    <h6 className="font-weight-bold mb-2">Row Details / Issues ({result.errors.length})</h6>
                    <div className="table-responsive" style={{ maxHeight: '360px', overflowY: 'auto' }}>
                      <table className="table table-sm table-bordered table-striped mb-0">
                        <thead className="thead-light">
                          <tr>
                            <th style={{ width: '90px' }}>Row</th>
                            <th style={{ width: '240px' }}>Identifier</th>
                            <th>Message</th>
                          </tr>
                        </thead>
                        <tbody>
                          {result.errors.map((err, idx) => (
                            <tr key={`${err.rowNumber}-${idx}`}>
                              <td>{err.rowNumber > 0 ? err.rowNumber : 'File'}</td>
                              <td>{err.identifier || '-'}</td>
                              <td>{err.message}</td>
                            </tr>
                          ))}
                        </tbody>
                      </table>
                    </div>
                  </>
                )}
              </div>
            </div>
          )}
        </>
      )}
    </div>
  );
}
